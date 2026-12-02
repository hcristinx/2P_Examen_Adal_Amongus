using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Oleadas")]
    public int numeroOleadas = 4;
    public int enemigosIniciales = 3;
    public int incrementoPorOleada = 2;
    public float tiempoEntreOleadas = 3f;
    public float tiempoPreparacion = 15f;   // Segundos antes de la primera oleada

    [Header("Caida del mapa")]
    public float alturaCaida = 5f;   // Metros bajo el inicio para regresar al jugador al punto de inicio

    [Header("Estado (solo lectura)")]
    public int oleadaActual = 0;
    public int enemigosVivos = 0;
    public int enemigosEliminados = 0;
    public bool juegoTerminado = false;

    private Spawner spawner;
    private UIManager ui;

    // Donde empieza el jugador, para regresarlo ahi al reiniciar
    private Transform jugador;
    private Vector3 posicionInicio;
    private Quaternion rotacionInicio;

    void Start()
    {
        Time.timeScale = 1f;
        spawner = FindFirstObjectByType<Spawner>();
        ui = FindFirstObjectByType<UIManager>();

        GameObject j = GameObject.FindGameObjectWithTag("Player");
        if (j != null)
        {
            jugador = j.transform;
            posicionInicio = jugador.position;
            rotacionInicio = jugador.rotation;
        }

        // Tiempo para tomar la espada y practicar antes de que lleguen los enemigos
        Invoke(nameof(IniciarOleada), tiempoPreparacion);
    }

    public void IniciarOleada()
    {
        if (juegoTerminado)
        {
            return;
        }

        oleadaActual++;

        // Cada oleada trae mas enemigos que la anterior
        int cantidad = enemigosIniciales + incrementoPorOleada * (oleadaActual - 1);
        spawner.GenerarOleada(cantidad);

        Debug.Log("Oleada " + oleadaActual + ": " + cantidad + " enemigos");

        if (ui != null)
        {
            ui.ActualizarOleada(oleadaActual, numeroOleadas);
            ui.ActualizarEliminados(enemigosEliminados);
        }
    }

    // Lo llama el Spawner cada vez que crea un enemigo
    public void EnemigoGenerado()
    {
        enemigosVivos++;
    }

    // Lo llama EnemyHealth cuando un enemigo muere
    public void EnemigoEliminado()
    {
        enemigosVivos--;
        enemigosEliminados++;

        if (ui != null)
        {
            ui.ActualizarEliminados(enemigosEliminados);
        }

        // La oleada termina cuando no quedan vivos y el Spawner ya genero a todos
        if (enemigosVivos <= 0 && spawner.TerminoDeGenerar())
        {
            if (oleadaActual >= numeroOleadas)
            {
                Victoria();
            }
            else
            {
                Invoke(nameof(IniciarOleada), tiempoEntreOleadas);
            }
        }
    }

    public void Victoria()
    {
        TerminarJuego("¡VICTORIA!");
    }

    public void Derrota()
    {
        TerminarJuego("DERROTA");
    }

    void TerminarJuego(string resultado)
    {
        if (juegoTerminado)
        {
            return;
        }

        juegoTerminado = true;

        // Pausar el juego y liberar el cursor para poder dar clic al boton
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (ui != null)
        {
            ui.MostrarFinal(resultado, enemigosEliminados, oleadaActual);
        }
    }

    // Lo llama el boton Reiniciar
    public void Reiniciar()
    {
        ReiniciarPartida();
    }

    // Reinicia todo sin cambiar de escena
    public void ReiniciarPartida()
    {
        CancelInvoke();
        Time.timeScale = 1f;

        // Quitar los enemigos y las cajas de municion que quedaron en el mapa
        foreach (EnemyHealth enemigo in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            Destroy(enemigo.gameObject);
        }

        foreach (AmmoPickup caja in FindObjectsByType<AmmoPickup>(FindObjectsSortMode.None))
        {
            Destroy(caja.gameObject);
        }

        spawner.Reiniciar();

        // Regresar al jugador al inicio con la vida completa
        if (jugador != null)
        {
            RegresarAlInicio();

            PlayerHealth vida = jugador.GetComponent<PlayerHealth>();
            if (vida != null)
            {
                vida.Reiniciar();
            }
        }

        // Arma recargada
        Weapon arma = FindFirstObjectByType<Weapon>();
        if (arma != null)
        {
            arma.Reiniciar();
        }

        oleadaActual = 0;
        enemigosVivos = 0;
        enemigosEliminados = 0;
        juegoTerminado = false;

        if (ui != null)
        {
            ui.OcultarFinal();
            ui.ActualizarOleada(oleadaActual, numeroOleadas);
            ui.ActualizarEliminados(enemigosEliminados);
        }

        Invoke(nameof(IniciarOleada), tiempoPreparacion);
    }

    void Update()
    {
        // Red de seguridad: si el jugador se sale del mapa y cae, regresa al punto de inicio
        if (jugador != null && jugador.position.y < posicionInicio.y - alturaCaida)
        {
            Debug.Log("El jugador se cayo del mapa: regresa al inicio");
            RegresarAlInicio();
        }
    }

    void RegresarAlInicio()
    {
        // El CharacterController del XR Origin no deja mover el transform si esta encendido
        CharacterController cc = jugador.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        jugador.SetPositionAndRotation(posicionInicio, rotacionInicio);
        if (cc != null) cc.enabled = true;
    }
}
