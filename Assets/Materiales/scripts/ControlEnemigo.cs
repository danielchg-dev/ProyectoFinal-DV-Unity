using UnityEngine;                     // Librería base de Unity
using UnityEngine.AI;                  // Para el NavMeshAgent (malla de navegación)
using System.Collections;              // Para las co-rutinas (IEnumerator)

// Va en el prefab Enemigo (robot de seguridad Kyle). Persigue al jugador por la NavMesh,
// lo ataca cuando está cerca y avisa al GameManager cuando su Vida llega a 0.
[RequireComponent(typeof(NavMeshAgent))]
public class ControlEnemigo : MonoBehaviour
{
    [Header("Persecución")]
    public float distanciaDeteccion = 30f; // Desde qué distancia empieza a perseguir al jugador
    public float distanciaAtaque = 1.8f;   // A qué distancia se detiene y ataca

    [Header("Ataque")]
    public int danio = 10;                 // Vida que le quita al jugador por golpe
    public float tiempoEntreAtaques = 1.5f;// Segundos entre un ataque y el siguiente
    public float retrasoGolpe = 0.6f;      // Segundos desde que empieza la animación hasta que "pega"
    public AudioClip sonidoAtaque;         // Sonido de la descarga eléctrica (opcional)

    [Header("Pasos")]
    public AudioClip[] sonidosPasos;       // Pasos metálicos (opcional). Los dispara la animación de caminar/correr
    [Range(0, 1)] public float volumenPasos = 0.4f;

    [HideInInspector] public bool registradoPorSpawner = false;   // Si lo creó el SpawnerEnemigos, ya está contado

    private NavMeshAgent agente;           // El agente de navegación (calcula la ruta con A*)
    private Animator animator;             // El Animator de Kyle (parámetros Velocidad, Atacar, Morir)
    private Vida vida;                     // Su resistencia a los rayos (script de Sebastián)
    private Transform jugador;             // El PlayerArmature (tag "Player")
    private VidaJugador vidaJugador;       // La vida del jugador, para hacerle daño
    private float proximoAtaque = 0f;      // Momento (Time.time) en que puede volver a atacar
    private bool muerteAvisada = false;    // Evita avisar dos veces al GameManager

    void Start()                           // Se ejecuta una vez al aparecer
    {
        agente = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        vida = GetComponent<Vida>();

        GameObject j = GameObject.FindGameObjectWithTag("Player");   // Busca al jugador por su tag
        if (j != null)
        {
            jugador = j.transform;
            vidaJugador = j.GetComponent<VidaJugador>();
        }

        if (GameManager.Instance != null && !registradoPorSpawner)
            GameManager.Instance.RegistrarEnemigo();   // Se suma a la cuenta de enemigos del nivel (si lo pusieron a mano)
    }

    void Update()                          // Se ejecuta cada frame
    {
        // 1) ¿Murió? La animación de morir la lanza el script Vida; aquí solo se detiene y avisa.
        if (vida != null && vida.EstaMuerto)
        {
            if (!muerteAvisada)
            {
                muerteAvisada = true;
                if (agente.isOnNavMesh) agente.isStopped = true;   // Deja de caminar
                agente.enabled = false;                            // Ya no usa la NavMesh
                PegarAlPiso();                                     // Cae acostado sobre el techo, no en el aire
                if (GameManager.Instance != null)
                    GameManager.Instance.EnemigoEliminado();       // Un enemigo menos en el nivel
            }
            return;
        }

        if (jugador == null || !agente.isOnNavMesh) return;       // Sin jugador o fuera de la NavMesh: no hace nada

        // 2) Si el jugador ya murió, se queda quieto
        if (vidaJugador != null && vidaJugador.EstaMuerto)
        {
            agente.isStopped = true;
            animator.SetFloat("Velocidad", 0f);
            return;
        }

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia <= distanciaAtaque)                         // 3) Está cerca: atacar
        {
            agente.isStopped = true;                               // Se detiene
            MirarAlJugador();                                      // Gira hacia el jugador
            if (Time.time >= proximoAtaque)
            {
                proximoAtaque = Time.time + tiempoEntreAtaques;
                StartCoroutine(Atacar());                          // Co-rutina: animación y luego el golpe
            }
        }
        else if (distancia <= distanciaDeteccion)                 // 4) Lo ve: perseguir
        {
            agente.isStopped = false;
            agente.SetDestination(jugador.position);              // El agente calcula la ruta en la NavMesh
        }
        else                                                       // 5) Muy lejos: quieto
        {
            agente.isStopped = true;
        }

        // La velocidad real del agente controla el Blend Tree: 0 = quieto, ~2 = caminar, ~4 = correr
        animator.SetFloat("Velocidad", agente.velocity.magnitude);
    }

    IEnumerator Atacar()                   // Co-rutina del ataque
    {
        animator.SetTrigger("Atacar");     // Lanza la animación de descarga eléctrica
        if (sonidoAtaque != null)
            Sonido.Reproducir(sonidoAtaque, transform.position, 1f);   // fuerte y claro, para que se note el ataque

        yield return new WaitForSeconds(retrasoGolpe);   // Espera al momento del "golpe" en la animación

        // Solo hace daño si sigue vivo y el jugador sigue cerca (pudo esquivarlo)
        if ((vida == null || !vida.EstaMuerto) && jugador != null && vidaJugador != null &&
            Vector3.Distance(transform.position, jugador.position) <= distanciaAtaque + 0.5f)
        {
            vidaJugador.RecibirDanio(danio);
        }
    }

    // Las animaciones Walk_N y Run_N del Starter Assets traen "Animation Events" que llaman a estos métodos
    // en cada pisada. Si no existen, Unity muestra un error, así que los definimos aquí.
    void OnFootstep(AnimationEvent evento)
    {
        if (evento.animatorClipInfo.weight < 0.5f) return;     // Solo la animación dominante del Blend Tree
        if (sonidosPasos == null || sonidosPasos.Length == 0) return;
        var clip = sonidosPasos[Random.Range(0, sonidosPasos.Length)];
        AudioSource.PlayClipAtPoint(clip, transform.position, volumenPasos);
    }

    void OnLand(AnimationEvent evento) { }   // Evento de aterrizaje del salto: el enemigo no salta

    void PegarAlPiso()                     // Baja al enemigo hasta la superficie que tiene debajo (rayo hacia abajo)
    {
        RaycastHit hit;
        Vector3 origen = transform.position + Vector3.up * 1f;
        // Ignora la capa Shootable (otros enemigos y obstáculos) para encontrar el techo/plataforma
        int mascara = ~LayerMask.GetMask("Shootable");
        if (Physics.Raycast(origen, Vector3.down, out hit, 3f, mascara, QueryTriggerInteraction.Ignore))
            transform.position = new Vector3(transform.position.x, hit.point.y, transform.position.z);
    }

    void MirarAlJugador()                  // Gira suavemente hacia el jugador (solo en el plano horizontal)
    {
        Vector3 direccion = jugador.position - transform.position;
        direccion.y = 0f;
        if (direccion.sqrMagnitude < 0.001f) return;
        Quaternion objetivo = Quaternion.LookRotation(direccion);
        transform.rotation = Quaternion.Slerp(transform.rotation, objetivo, 10f * Time.deltaTime);
    }
}
