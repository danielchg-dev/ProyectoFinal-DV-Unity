using UnityEngine;                     // Librería base de Unity
using TMPro;                           // Para el texto TextMeshPro (vida en números)

// Va en el PlayerArmature. Lleva la vida del jugador (0 a 100), la muestra en número
// y en la barra de vida (ProgressBar Pack), y al llegar a 0 dispara el Game Over.
public class VidaJugador : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 100;           // Vida con la que empieza el jugador
    private int vidaActual;                // Vida actual (interna)

    [Header("Interfaz")]
    public TextMeshProUGUI textoVida;      // Texto de la UI: "Vida: 100"
    public ProgressBar barraVida;          // Barra de vida del ProgressBar Pack (valor de 0 a 100)

    [Header("Sonido al recibir daño (opcional)")]
    public AudioClip sonidoDanio;          // Sonido cuando un enemigo golpea al jugador

    private bool muerto = false;           // Evita morir dos veces

    public bool EstaMuerto { get { return muerto; } }   // Los enemigos dejan de atacar si ya murió

    void Start()                           // Se ejecuta una vez al empezar
    {
        vidaActual = vidaMaxima;           // Arranca con la vida completa
        ActualizarUI();                    // Muestra 100 en el texto y la barra llena
    }

    public void RecibirDanio(int cantidad) // La llama ControlEnemigo cuando golpea al jugador
    {
        if (muerto) return;                                    // Si ya murió, no hace nada
        vidaActual = Mathf.Max(0, vidaActual - cantidad);      // Resta el daño sin bajar de 0
        ActualizarUI();                                        // Refresca el número y la barra

        if (sonidoDanio != null)
            Sonido.Reproducir(sonidoDanio, transform.position, 1f, 0.1f);   // Suena el golpe (casi 2D: es el jugador)

        if (vidaActual == 0) Morir();                          // Si llegó a 0, muere
    }

    void ActualizarUI()                    // Refresca el texto y la barra con la vida actual
    {
        if (textoVida != null) textoVida.text = "Vida: " + vidaActual;
        if (barraVida != null) barraVida.BarValue = 100f * vidaActual / vidaMaxima;   // La barra va de 0 a 100
    }

    void Morir()
    {
        muerto = true;                     // Marca que murió

        // Apaga el control del personaje para que no se siga moviendo
        var control = GetComponent<StarterAssets.ThirdPersonController>();
        if (control != null) control.enabled = false;

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();   // Muestra "Juego Terminado" y reinicia a los 10 s
    }
}
