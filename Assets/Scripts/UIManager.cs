using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoMunicion;
    public TextMeshProUGUI textoOleada;
    public TextMeshProUGUI textoEliminados;

    [Header("Pantalla final")]
    public GameObject panelFinal;
    public TextMeshProUGUI textoResultado;
    public TextMeshProUGUI textoEstadisticas;

    void Start()
    {
        panelFinal.SetActive(false);
    }

    public void ActualizarVida(float vida, float vidaMaxima)
    {
        textoVida.text = "Vida: " + Mathf.CeilToInt(vida) + " / " + vidaMaxima;
    }

    // Balas disponibles en el bolsillo. El "Recargando..." solo sale en el letrero de la espada
    public void ActualizarMunicion(int reserva, int maximo)
    {
        textoMunicion.text = "Balas: " + reserva + " / " + maximo;

        // Rojo cuando ya no quedan balas en el bolsillo
        textoMunicion.color = reserva == 0 ? Color.red : Color.white;
    }

    public void ActualizarOleada(int oleada, int total)
    {
        textoOleada.text = "Oleada: " + oleada + " / " + total;
    }

    public void ActualizarEliminados(int eliminados)
    {
        textoEliminados.text = "Eliminados: " + eliminados;
    }

    public void OcultarFinal()
    {
        panelFinal.SetActive(false);
    }

    public void MostrarFinal(string resultado, int eliminados, int oleada)
    {
        panelFinal.SetActive(true);
        textoResultado.text = resultado;
        textoEstadisticas.text = "Enemigos eliminados: " + eliminados + "\nOleada alcanzada: " + oleada;
    }
}
