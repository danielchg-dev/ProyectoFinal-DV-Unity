using UnityEngine;                     // Librería base de Unity

public class Vida : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 1;          // vida: obstáculo normal = 1, duro = 3, enemigo = 2
    private int currentHealth;         // vida actual (interna)

    [Header("Puntaje al destruir")]
    public int scoreValue = 10;        // puntos al destruirlo (enemigos = 20)

    [Header("Efectos al morir")]
    public GameObject deathEffect;     // prefab de explosión (War FX)
    public AudioClip deathSound;       // sonido al destruirse

    [Header("Solo enemigos (animación de morir)")]
    public bool hasDeathAnimation = false;  // los enemigos lo pondrán en true
    public Animator animator;               // el Animator del enemigo
    public string deathTrigger = "Die";     // nombre del trigger de la animación
    public float destroyDelay = 1.5f;       // espera antes de borrar

    private bool isDead = false;       // evita destruirlo dos veces

    public bool EstaMuerto { get { return isDead; } }  // otros scripts (ControlEnemigo) preguntan si ya murió

    void Awake()
    {
        currentHealth = maxHealth;     // arranca con la vida completa
    }

    public void TakeDamage(int amount)  // la llama el ShootController al impactar
    {
        if (isDead) return;             // si ya murió, no hace nada
        currentHealth -= amount;        // resta el daño
        if (currentHealth <= 0) Die();  // si llega a 0, muere
    }

    void Die()
    {
        isDead = true;                  // marca que ya murió

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(scoreValue);   // suma el puntaje

        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);  // crea la explosión

        if (deathSound != null)
            Sonido.Reproducir(deathSound, transform.position, 1f);               // reproduce el sonido (fuerte y claro)

        if (hasDeathAnimation && animator != null)       // si es enemigo con animación
        {
            animator.SetTrigger(deathTrigger);           // dispara la animación de morir
            Collider col = GetComponent<Collider>();
            if (col != null) col.enabled = false;        // apaga el collider mientras muere
            Destroy(gameObject, destroyDelay);           // lo borra tras la animación
        }
        else
        {
            Destroy(gameObject);                         // obstáculos: se borran de una
        }
    }
}