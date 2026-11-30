using UnityEngine;                     // Librería base de Unity
using System.Collections;              // Co-rutina de la bajada

// Helicóptero autónomo de la policía (hackeado por el robot) que espera en el aire sobre el helipuerto.
// No aterriza mientras queden agentes de Voltra Robotics: cuando el GameManager llega a 0 enemigos,
// baja lentamente hasta el helipuerto. Las hélices las gira su propio Animator (Helicopter_Idle).
public class AterrizajeHelicoptero : MonoBehaviour
{
    public Transform puntoAterrizaje;      // Centro del helipuerto (la ZonaFinal)
    public float alturaEspera = 35f;       // A cuántos metros sobre el helipuerto espera
    public float duracionBajada = 10f;     // Segundos que tarda en aterrizar
    public float balanceo = 0.6f;          // Metros que sube y baja mientras espera (se ve "vivo")
    public AudioClip sonidoAterrizaje;     // Sonido al empezar a bajar (opcional)

    private Vector3 posicionEspera;        // Dónde espera en el aire
    private bool huboEnemigos = false;     // Evita aterrizar antes de que aparezcan los enemigos
    private bool bajando = false;          // Ya empezó a bajar

    void Start()
    {
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;   // No estorba al jugador
        posicionEspera = puntoAterrizaje.position + Vector3.up * alturaEspera;
        transform.position = posicionEspera;
    }

    void Update()
    {
        if (bajando || GameManager.Instance == null) return;

        // Mientras espera: se balancea suavemente en el aire
        transform.position = posicionEspera + Vector3.up * Mathf.Sin(Time.time * 1.2f) * balanceo;

        int quedan = GameManager.Instance.EnemigosRestantes;
        if (quedan > 0) huboEnemigos = true;                    // Ya hay agentes en el nivel
        else if (huboEnemigos) StartCoroutine(Aterrizar());      // ¡Zona despejada!
    }

    IEnumerator Aterrizar()                // Co-rutina: baja suave hasta el helipuerto
    {
        bajando = true;
        if (sonidoAterrizaje != null) Sonido.Reproducir(sonidoAterrizaje, transform.position, 1f, 0.2f);

        Vector3 inicio = transform.position;
        for (float t = 0f; t < duracionBajada; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / duracionBajada);   // Arranca y frena suave
            transform.position = Vector3.Lerp(inicio, puntoAterrizaje.position, k);
            yield return null;
        }
        transform.position = puntoAterrizaje.position;
    }
}
