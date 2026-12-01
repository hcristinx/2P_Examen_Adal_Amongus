using UnityEngine;

// Solo tiene la logica del arma. No sabe de donde viene la orden de disparar o recargar:
// la llama EntradaArma (mouse/teclado) y despues la llamaran los controles de VR.
public class Weapon : MonoBehaviour
{
    [Header("Disparo")]
    public float fireRate = 0.3f;      // Segundos entre cada disparo
    public float danio = 25f;          // Vida que le quita a un enemigo
    public float alcance = 100f;       // Distancia maxima del Raycast
    // De donde sale el Raycast. Vacio = este objeto (la camara en el FPS); en VR, la punta de la espada
    public Transform origenRaycast;

    [Header("Bala visual")]
    public GameObject balaPrefab;      // Esfera que se ve salir de la pistola
    public Transform puntoDisparo;     // Boca de la pistola

    [Header("Particulas")]
    public ParticleSystem particulaDisparo;   // Destello en la punta al disparar
    public GameObject particulaImpacto;       // Prefab que aparece donde pega el rayo

    [Header("Municion")]
    public int capacidadCargador = 10;
    public int municionActual = 10;
    public int reservaMaxima = 40;
    public int municionReserva = 40;
    public float tiempoRecarga = 1.5f;

    [Header("Reserva automatica")]
    // Si el jugador se queda sin balas (cargador y reserva en 0),
    // despues de este tiempo la reserva se rellena sola
    public float tiempoParaRestaurar = 5f;

    [Header("Animacion")]
    // Animator del arma con los estados Reposo, Disparo y Recarga (triggers "Disparo" y "Recarga").
    // Con Animator, la municion se llena cuando la animacion de recarga llama a FinRecarga()
    public Animator animador;

    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip sonidoDisparo;
    public AudioClip sonidoVacio;
    public AudioClip sonidoRecarga;

    private float _nextFireTime;
    private float _finRecarga;
    private bool _recargando = false;
    private float _tiempoSinBalas = 0f;
    private UIManager ui;

    // Ultimos valores que se mostraron en el HUD
    private int _ultimoCargador = -1;
    private int _ultimaReserva = -1;
    private bool _ultimoRecargando = false;

    void Start()
    {
        ui = FindFirstObjectByType<UIManager>();

        if (animador == null)
        {
            animador = GetComponent<Animator>();
        }
    }

    void Update()
    {
        // Juego en pausa (pantalla final): no disparar
        if (Time.timeScale == 0f)
        {
            return;
        }

        // Terminar la recarga cuando ya paso el tiempo
        // (con Animator normalmente la termina antes el Animation Event, ver FinRecarga)
        if (_recargando && Time.time >= _finRecarga)
        {
            TerminarRecarga();
        }

        RevisarReserva();

        // Optimizacion: solo reescribir el texto del HUD cuando la municion cambia,
        // no en cada cuadro
        if (ui != null && (municionActual != _ultimoCargador || municionReserva != _ultimaReserva
            || _recargando != _ultimoRecargando))
        {
            ui.ActualizarMunicion(municionActual, municionReserva, _recargando);
            _ultimoCargador = municionActual;
            _ultimaReserva = municionReserva;
            _ultimoRecargando = _recargando;
        }
    }

    public void Disparar()
    {
        // Respetar la cadencia y no disparar mientras recarga
        if (Time.time < _nextFireTime || _recargando)
        {
            return;
        }

        _nextFireTime = Time.time + fireRate;

        // Cargador vacio: solo suena el clic
        if (municionActual <= 0)
        {
            audioSource.PlayOneShot(sonidoVacio);
            return;
        }

        municionActual--;
        audioSource.PlayOneShot(sonidoDisparo);

        if (animador != null)
        {
            animador.SetTrigger("Disparo");
        }

        // Rayo desde el origen (camara en el FPS o punta del arma en VR) hacia donde apunta
        Transform origen = origenRaycast != null ? origenRaycast : transform;
        RaycastHit hit;
        // QueryTriggerInteraction.Ignore: el rayo atraviesa triggers como las cajas de municion
        bool golpeo = Physics.Raycast(origen.position, origen.forward, out hit, alcance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        CrearBala(golpeo, hit, origen);

        if (particulaDisparo != null)
        {
            particulaDisparo.Play();
        }

        if (golpeo)
        {
            Debug.Log("El disparo golpeó: " + hit.collider.name);

            // Chispas donde pego el rayo, mirando hacia afuera de la superficie
            if (particulaImpacto != null)
            {
                Instantiate(particulaImpacto, hit.point, Quaternion.LookRotation(hit.normal));
            }

            // Buscar la vida del enemigo en el objeto golpeado o en sus padres
            EnemyHealth enemigo = hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemigo != null)
            {
                enemigo.RecibirDanio(danio);
            }

            // Si es un blanco de la zona de practica, avisarle
            Blanco blanco = hit.collider.GetComponentInParent<Blanco>();

            if (blanco != null)
            {
                blanco.RecibirDisparo();
            }
        }
    }

    void CrearBala(bool golpeo, RaycastHit hit, Transform origen)
    {
        if (balaPrefab == null || puntoDisparo == null)
        {
            return;
        }

        // La bala apunta hacia donde pego el rayo (o hacia el frente si no pego en nada)
        Vector3 destino = golpeo ? hit.point : origen.position + origen.forward * alcance;
        Quaternion direccion = Quaternion.LookRotation(destino - puntoDisparo.position);

        GameObject bala = Instantiate(balaPrefab, puntoDisparo.position, direccion);

        // Que la bala no choque con el jugador al salir
        Collider colBala = bala.GetComponent<Collider>();
        foreach (Collider col in GetComponentsInParent<Collider>())
        {
            Physics.IgnoreCollision(colBala, col);
        }

        // Ni con el arma misma (la espada tiene colliders en sus piezas)
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            Physics.IgnoreCollision(colBala, col);
        }
    }

    public void Recargar()
    {
        // No recargar si ya esta recargando, si el cargador esta lleno o si no hay reserva
        if (_recargando || municionActual >= capacidadCargador || municionReserva <= 0)
        {
            return;
        }

        _recargando = true;
        _finRecarga = Time.time + tiempoRecarga;
        audioSource.PlayOneShot(sonidoRecarga);

        if (animador != null)
        {
            animador.SetTrigger("Recarga");
            // La municion la llena el Animation Event al final del clip (FinRecarga).
            // El tiempo solo es de respaldo por si el evento no llegara
            _finRecarga = Time.time + tiempoRecarga + 1f;
        }
    }

    // La llama el Animation Event del ultimo cuadro de la animacion de recarga
    public void FinRecarga()
    {
        if (_recargando)
        {
            TerminarRecarga();
        }
    }

    void TerminarRecarga()
    {
        _recargando = false;

        // Pasar balas de la reserva al cargador
        int diferencia = capacidadCargador - municionActual;
        int recarga = Mathf.Min(diferencia, municionReserva);

        municionActual += recarga;
        municionReserva -= recarga;
    }

    void RevisarReserva()
    {
        if (TieneBalas())
        {
            _tiempoSinBalas = 0f;
            return;
        }

        // Contar cuanto tiempo lleva el jugador sin ninguna bala
        _tiempoSinBalas += Time.deltaTime;

        if (_tiempoSinBalas >= tiempoParaRestaurar)
        {
            municionReserva = reservaMaxima;
            _tiempoSinBalas = 0f;
        }
    }

    // Cuenta el cargador y la reserva
    public bool TieneBalas()
    {
        return municionActual > 0 || municionReserva > 0;
    }

    // La usa la caja de municion
    public void AgregarMunicion(int cantidad)
    {
        municionReserva += cantidad;
    }

    // La usa GameManager al reiniciar la partida: cargador y reserva llenos
    public void Reiniciar()
    {
        municionActual = capacidadCargador;
        municionReserva = reservaMaxima;
        _recargando = false;
        _tiempoSinBalas = 0f;
    }

    public bool EstaRecargando()
    {
        return _recargando;
    }
}
