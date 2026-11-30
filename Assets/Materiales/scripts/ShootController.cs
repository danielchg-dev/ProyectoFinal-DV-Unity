using UnityEngine;                          // Librería base de Unity

public class ShootController : MonoBehaviour
{
    public GameObject Player;                // El jugador (origen del rayo)
    public float TimeBetweenShooting = 1f;   // Tiempo entre disparos
    public float range = 100f;               // Alcance del rayo

    public int damage = 1;                   // Daño por rayo
    public GameObject impactEffect;          // Partículas de impacto por cada rayo (opcional)
    public AudioSource audioSource;          // Fuente de audio para el disparo
    public AudioClip shootClip;              // Sonido al disparar
    public AudioClip impactClip;             // Sonido al impactar

    float timer;                             // Temporizador interno
    Ray shootRay;                            // El rayo
    RaycastHit shootHit;                     // Info del impacto
    int shootableMask;                       // Capa de objetos disparables
    LineRenderer gunLine;                    // La línea visual del rayo
    Light gunLight;                          // La luz del disparo
    float effectsDisplayTime = 1.2f;         // Cuánto se ven los efectos

    private InputSystem_Actions controls;    // Sistema de input

    void Awake()
    {
        shootableMask = LayerMask.GetMask("Shootable");  // guarda la capa "Shootable"
        gunLine = GetComponent<LineRenderer>();          // obtiene la línea
        gunLight = GetComponent<Light>();                // obtiene la luz
        controls = new InputSystem_Actions();            // crea el input
    }

    void OnEnable()
    {
        controls.Enable();                   // enciende el input
    }

    void OnDisable()
    {
        controls.Disable();                  // apaga TODO el input (evita la advertencia)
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

        if (controls.Player.Attack.WasPressedThisFrame())  // si se presiona disparar
        {
            Shoot();                         // dispara
        }
    }

    void Shoot()
    {
        Vector3 location = new Vector3(                      // posición de origen del rayo
            Player.transform.position.x,
            Player.transform.position.y + 1.1f,             // un poco arriba del jugador
            Player.transform.position.z
        );

        timer = 0f;                          // reinicia el temporizador
        gunLine.enabled = true;              // muestra la línea
        gunLight.enabled = true;             // muestra la luz
        shootRay.origin = location;          // origen del rayo
        shootRay.direction = transform.forward;  // dirección hacia adelante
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
    }

    void DisableEffects()
    {
        gunLine.enabled = false;             // apaga la línea
        gunLight.enabled = false;            // apaga la luz
    }
}