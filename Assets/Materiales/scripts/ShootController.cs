using UnityEngine;                          // Librería base de Unity
using System.Collections;                   // Para las co-rutinas (IEnumerator)
using UnityEngine.InputSystem;              // Para AddBinding (añadir la tecla Ctrl al disparo)

public class ShootController : MonoBehaviour
{
    public GameObject Player;                // El jugador (origen del rayo si no hay ojos)
    public float TimeBetweenShooting = 1f;   // Tiempo entre disparos
    public float range = 100f;               // Alcance del rayo

    public int damage = 1;                   // Daño por rayo
    public GameObject impactEffect;          // Partículas de impacto por cada rayo (opcional)
    public AudioSource audioSource;          // Fuente de audio para el disparo
    public AudioClip shootClip;              // Sonido al disparar
    public AudioClip impactClip;             // Sonido al impactar

    [Header("Disparo desde los ojos (opcional)")]
    public Transform ojos;                   // Punto entre los ojos del robot: de aquí sale el rayo
    public Light luzOjos;                    // Luz de los ojos: se carga antes del disparo y destella
    public bool apuntarConCamara = false;    // true = el rayo va hacia el centro de la pantalla (la mira)

    [Header("Animación de disparo (opcional)")]
    public Animator animator;                // Animator del jugador
    public string parametroDisparo = "isSendingMagic";  // Bool del Animator que lanza la animación
    public float retrasoDisparo = 0.35f;     // Segundos desde que empieza la animación hasta que sale el rayo
    public float duracionAnimacion = 0.8f;   // Segundos que se mantiene la pose de disparo

    float timer;                             // Temporizador interno
    Ray shootRay;                            // El rayo
    RaycastHit shootHit;                     // Info del impacto
    int shootableMask;                       // Capa de objetos disparables
    int apuntarMask;                         // Capas que detienen la mira (todas menos la del jugador)
    LineRenderer gunLine;                    // La línea visual del rayo
    Light gunLight;                          // La luz del disparo
    float effectsDisplayTime = 1.2f;         // Cuánto se ven los efectos
    float anchoRayo;                         // Ancho original del rayo (para animarlo)
    bool disparando = false;                 // Evita lanzar otro disparo mientras dura la animación

    private InputSystem_Actions controls;    // Sistema de input

    void Awake()
    {
        shootableMask = LayerMask.GetMask("Shootable");  // guarda la capa "Shootable"
        gunLine = GetComponent<LineRenderer>();          // obtiene la línea
        gunLight = GetComponent<Light>();                // obtiene la luz
        anchoRayo = gunLine.widthMultiplier;             // recuerda el ancho del rayo
        apuntarMask = Player != null ? ~(1 << Player.layer) : ~0;   // la mira ignora al propio jugador
        if (luzOjos != null) luzOjos.intensity = 0f;     // los ojos empiezan apagados
        controls = new InputSystem_Actions();            // crea el input
        controls.Player.Attack.AddBinding("<Keyboard>/leftCtrl");   // también se dispara con Ctrl
    }

    void OnEnable()
    {
        controls.Enable();                   // enciende el input
    }

    void OnDisable()
    {
        controls.Disable();                  // apaga TODO el input (evita la advertencia)
        disparando = false;                  // si se apaga a mitad de un disparo, queda listo para el siguiente
    }

    void OnDestroy()
    {
        controls.Dispose();                  // libera el input al destruir el objeto (arregla la fuga)
    }

    void Update()
    {
        timer += Time.deltaTime;             // avanza el temporizador

        if (timer >= TimeBetweenShooting * effectsDisplayTime)
        {
            DisableEffects();                // apaga los efectos tras un rato
        }

        if (controls.Player.Attack.WasPressedThisFrame() && !disparando)  // si se presiona disparar (clic o Ctrl)
        {
            if (animator != null) StartCoroutine(DisparoAnimado());  // con animación: primero la pose, luego el rayo
            else Shoot();                                           // sin animación: dispara de una
        }
    }

    // Co-rutina: animación de lanzar -> los ojos se cargan -> sale el rayo -> vuelve a la animación normal
    IEnumerator DisparoAnimado()
    {
        disparando = true;
        animator.SetBool(parametroDisparo, true);        // empieza la animación de disparo
        if (apuntarConCamara) GirarHacia(PuntoDeMira()); // el robot se gira hacia donde apunta la mira

        float t = 0f;
        while (t < retrasoDisparo)                       // carga: la luz de los ojos sube poco a poco
        {
            t += Time.deltaTime;
            if (luzOjos != null) luzOjos.intensity = Mathf.Lerp(0f, 3f, t / retrasoDisparo);
            yield return null;                           // espera al siguiente frame
        }

        Shoot();                                         // ¡sale el rayo de los ojos!

        yield return new WaitForSeconds(Mathf.Max(0f, duracionAnimacion - retrasoDisparo));
        animator.SetBool(parametroDisparo, false);       // vuelve a quieto/caminar/correr
        disparando = false;
    }

    void Shoot()
    {
        // Origen del rayo: los ojos del robot (o, si no hay, un poco arriba del jugador como antes)
        Vector3 location = ojos != null ? ojos.position : new Vector3(
            Player.transform.position.x,
            Player.transform.position.y + 1.1f,             // un poco arriba del jugador
            Player.transform.position.z
        );

        // Dirección: hacia la mira del centro de la pantalla, o hacia adelante del jugador
        Vector3 direccion = transform.forward;
        if (apuntarConCamara && Camera.main != null)
            direccion = (PuntoDeMira() - location).normalized;

        timer = 0f;                          // reinicia el temporizador
        gunLine.enabled = true;              // muestra la línea
        gunLight.enabled = true;             // muestra la luz
        shootRay.origin = location;          // origen del rayo
        shootRay.direction = direccion;      // dirección del rayo
        gunLine.SetPosition(0, location);    // punto de inicio de la línea

        if (audioSource != null && shootClip != null)
            audioSource.PlayOneShot(shootClip);             // sonido de disparo

        if (Physics.Raycast(shootRay, out shootHit, range, shootableMask))  // si impacta algo "Shootable"
        {
            gunLine.SetPosition(1, shootHit.point);         // la línea termina en el impacto

            if (impactEffect != null)                       // partículas de impacto
                Instantiate(impactEffect, shootHit.point, Quaternion.LookRotation(shootHit.normal));

            if (impactClip != null)                         // sonido de impacto
                AudioSource.PlayClipAtPoint(impactClip, shootHit.point);

            Vida vida = shootHit.collider.GetComponent<Vida>();  // busca el componente Vida
            if (vida != null)
                vida.TakeDamage(damage);                    // le hace daño (no lo destruye de una)
        }
        else
        {
            gunLine.SetPosition(1, shootRay.origin + shootRay.direction * range);  // si no impacta, línea al máximo alcance
        }

        StartCoroutine(AnimarRayo());        // el rayo nace grueso y se adelgaza
    }

    // Co-rutina: el rayo empieza grueso y brillante y se apaga en 0,3 s
    IEnumerator AnimarRayo()
    {
        float t = 0f, duracion = 0.3f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float k = 1f - t / duracion;                     // va de 1 a 0
            gunLine.widthMultiplier = anchoRayo * (1f + 2f * k);
            if (luzOjos != null) luzOjos.intensity = 6f * k; // destello de los ojos
            // El inicio del rayo sigue a los ojos mientras se ve: si el jugador camina, no queda atrás atravesándolo
            if (ojos != null) gunLine.SetPosition(0, ojos.position);
            yield return null;
        }
        gunLine.widthMultiplier = anchoRayo;                 // deja el ancho como estaba
        gunLine.enabled = false;                             // apaga la línea
        if (luzOjos != null) luzOjos.intensity = 0f;         // apaga los ojos
    }

    // Punto al que apunta el centro de la pantalla (la mira), empezando el rayo delante del jugador
    Vector3 PuntoDeMira()
    {
        Transform cam = Camera.main.transform;
        Vector3 origen = ojos != null ? ojos.position : transform.position;
        float delante = Mathf.Max(0f, Vector3.Dot(origen - cam.position, cam.forward));   // salta lo que hay entre la cámara y el robot
        Vector3 inicio = cam.position + cam.forward * delante;
        if (Physics.Raycast(inicio, cam.forward, out RaycastHit hit, range, apuntarMask, QueryTriggerInteraction.Ignore))
            return hit.point;
        return inicio + cam.forward * range;
    }

    void GirarHacia(Vector3 punto)           // gira al jugador (solo en horizontal) hacia el punto
    {
        Vector3 dir = punto - Player.transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f) Player.transform.rotation = Quaternion.LookRotation(dir);
    }

    void DisableEffects()
    {
        gunLine.enabled = false;             // apaga la línea
        gunLight.enabled = false;            // apaga la luz
    }
}
