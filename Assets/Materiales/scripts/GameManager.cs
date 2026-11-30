using UnityEngine;                    // Librería base de Unity
using UnityEngine.SceneManagement;    // Para recargar la escena (reinicio)
using TMPro;                          // Para el texto TextMeshPro (puntaje)

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;    // Referencia global: otros scripts usan GameManager.Instance

    [Header("Puntaje")]
    public int score = 0;                  // Puntaje acumulado
    public TextMeshProUGUI scoreText;      // Texto de la UI donde se muestra el puntaje

    [Header("Game Over")]
    public GameObject gameOverPanel;       // Panel con el mensaje (oculto al inicio)
    public Transform player;               // El jugador, para vigilar su posición
    public float fallThreshold = -10f;     // Si el jugador baja de esta altura (Y), murió
    public float restartDelay = 10f;       // Segundos tras el mensaje antes de reiniciar

    [Header("Retraso del mensaje")]
    public float messageDelay = 6f;        // Segundos entre caer y que aparezca el mensaje

    [Header("Sonido Game Over")]
    public AudioSource gameOverSound;      // El sonido que suena al morir

    [Header("Enemigos y niveles")]
    public TextMeshProUGUI enemiesText;    // Texto opcional "Enemigos: N" en la UI
    public GameObject victoryPanel;        // Panel que aparece al destruir a todos los enemigos (oculto al inicio)
    public TextMeshProUGUI victoryText;    // Texto del panel de victoria
    public float nextLevelDelay = 4f;      // Segundos entre "Nivel completado" y cargar el siguiente nivel

    [Header("Zona final (opcional)")]
    public bool requiereZonaFinal = false; // Nivel 2: además de destruir a todos, hay que llegar al helipuerto
    public TextMeshProUGUI mensajeText;    // Texto para mensajes temporales ("Corre al helipuerto", etc.)

    private bool isGameOver = false;       // Bandera: evita disparar el game over varias veces
    private int enemigosRestantes = 0;     // Cuántos enemigos quedan vivos en el nivel
    private bool enZonaFinal = false;      // ¿El jugador está parado en la zona final?

    public int EnemigosRestantes { get { return enemigosRestantes; } }   // Lo lee el helicóptero del Nivel 2

    // "static" = la variable pertenece a la CLASE y no a un objeto, así que sobrevive al cambio de escena.
    // Guarda el puntaje con el que empezó el nivel actual (para pasarlo del Nivel 1 al Nivel 2).
    private static int puntajeAlIniciarNivel = 0;

    void Awake()                           // Se ejecuta una vez, antes que Start
    {
        if (Instance == null) Instance = this;        // Si no hay otro, este es el oficial
        else { Destroy(gameObject); return; }          // Borra duplicados (patrón Singleton)
    }

    void OnDestroy()                       // Al cambiar de escena se destruye este GameManager
    {
        if (Instance == this) Instance = null;         // Libera la referencia para el GameManager de la nueva escena
    }

    void Start()                           // Se ejecuta una vez al empezar
    {
        score = puntajeAlIniciarNivel;     // Arranca con el puntaje que traía del nivel anterior (0 en el Nivel 1)
        UpdateScoreUI();                   // Muestra el puntaje inicial
        UpdateEnemiesUI();                 // Muestra los enemigos restantes
        if (gameOverPanel != null) gameOverPanel.SetActive(false);  // Oculta el mensaje al arrancar
        if (victoryPanel != null) victoryPanel.SetActive(false);    // Oculta el panel de victoria al arrancar
        if (mensajeText != null) mensajeText.gameObject.SetActive(false);  // Oculta los mensajes temporales
    }

    void Update()                          // Se ejecuta en cada frame
    {
        // Si el juego sigue, hay jugador, y su altura Y es menor al límite -> cayó al vacío
        if (!isGameOver && player != null && player.position.y < fallThreshold)
            GameOver();                    // Dispara el game over
    }

    public void AddScore(int points)       // La llaman obstáculos y enemigos al destruirse
    {
        score += points;                   // Suma los puntos
        UpdateScoreUI();                   // Actualiza el texto
    }

    void UpdateScoreUI()                   // Refresca el texto del puntaje
    {
        if (scoreText != null) scoreText.text = "Puntaje: " + score;  // Evita error si no hay texto
    }

    // ---------- Enemigos ----------

    public void RegistrarEnemigo(int cantidad = 1)   // La llama cada enemigo al aparecer (o el spawner con el total)
    {
        enemigosRestantes += cantidad;               // Suma a la cuenta de enemigos vivos
        UpdateEnemiesUI();                           // Actualiza el texto
    }

    public void EnemigoEliminado()                   // La llama ControlEnemigo cuando su Vida llega a 0
    {
        enemigosRestantes--;                         // Un enemigo menos
        UpdateEnemiesUI();                           // Actualiza el texto
        if (enemigosRestantes <= 0 && !isGameOver)   // Si ya no queda ninguno (y el jugador sigue vivo)...
        {
            if (!requiereZonaFinal || enZonaFinal)
                NivelCompletado();                   // ...¡ganó el nivel!
            else
                MostrarMensaje("Zona despejada. El helicóptero está aterrizando", 5f);   // Falta llegar a la zona final
        }
    }

    // ---------- Zona final (la llama el script ZonaFinal) ----------

    public void JugadorEnZonaFinal()                 // El jugador entró a la zona final
    {
        if (isGameOver) return;
        enZonaFinal = true;
        if (enemigosRestantes <= 0) NivelCompletado();                         // Ya no hay enemigos: gana
        else MostrarMensaje("El helicóptero no aterrizará: quedan " + enemigosRestantes + " agentes de Voltra", 3f);   // Todavía no
    }

    public void JugadorSalioDeZonaFinal()            // El jugador salió de la zona final
    {
        enZonaFinal = false;
    }

    public void MostrarMensaje(string texto, float segundos)   // Mensaje temporal en el centro de la pantalla
    {
        if (mensajeText == null) return;
        mensajeText.text = texto;
        mensajeText.gameObject.SetActive(true);
        CancelInvoke(nameof(OcultarMensaje));        // Si había otro mensaje, reinicia el tiempo
        Invoke(nameof(OcultarMensaje), segundos);
    }

    void OcultarMensaje()
    {
        if (mensajeText != null) mensajeText.gameObject.SetActive(false);
    }

    void UpdateEnemiesUI()                           // Refresca el texto de enemigos restantes
    {
        if (enemiesText != null) enemiesText.text = "Enemigos: " + Mathf.Max(0, enemigosRestantes);
    }

    void NivelCompletado()                           // Todos los enemigos destruidos
    {
        isGameOver = true;                           // Detiene la revisión de caída mientras se muestra el mensaje
        CancelInvoke(nameof(OcultarMensaje)); OcultarMensaje();             // Quita cualquier mensaje temporal
        int siguiente = SceneManager.GetActiveScene().buildIndex + 1;      // Índice de la siguiente escena del build
        bool haySiguiente = siguiente < SceneManager.sceneCountInBuildSettings;

        if (victoryText != null)
            victoryText.text = haySiguiente ? "¡Nivel completado!" : "¡Escapaste!";
        if (victoryPanel != null) victoryPanel.SetActive(true);            // Muestra el panel de victoria

        if (haySiguiente)
        {
            puntajeAlIniciarNivel = score;           // Guarda el puntaje para el siguiente nivel
            Invoke(nameof(CargarSiguienteNivel), nextLevelDelay);         // Espera y carga el siguiente nivel
        }
    }

    void CargarSiguienteNivel()                      // Carga la escena que sigue en Build Settings
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // ---------- Game Over ----------

    public void GameOver()                 // Se llama al morir (por caída, o por vida en 0 desde VidaJugador)
    {
        if (isGameOver) return;                             // Si ya se disparó (caída + vida a la vez), no repite
        isGameOver = true;                                  // Marca que moriste (evita repetir)
        if (gameOverSound != null) gameOverSound.Play();    // Suena de INMEDIATO al caer
        Invoke(nameof(ShowGameOverMessage), messageDelay);  // Espera 'messageDelay' seg y luego muestra el mensaje
    }

    void ShowGameOverMessage()             // Se ejecuta tras el retraso
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);  // AHORA aparece el mensaje
        Invoke(nameof(RestartGame), restartDelay);                 // Programa el reinicio (10 s después)
    }

    void RestartGame()                     // Reinicia el nivel
    {
        // Vuelve a cargar la escena actual (por su índice en Build Settings)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}