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

    private bool isGameOver = false;       // Bandera: evita disparar el game over varias veces

    void Awake()                           // Se ejecuta una vez, antes que Start
    {
        if (Instance == null) Instance = this;        // Si no hay otro, este es el oficial
        else { Destroy(gameObject); return; }          // Borra duplicados (patrón Singleton)
    }

    void Start()                           // Se ejecuta una vez al empezar
    {
        UpdateScoreUI();                   // Muestra el puntaje inicial (0)
        if (gameOverPanel != null) gameOverPanel.SetActive(false);  // Oculta el mensaje al arrancar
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

    public void GameOver()                 // Se llama al morir (por caída, o luego por vida en 0)
    {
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