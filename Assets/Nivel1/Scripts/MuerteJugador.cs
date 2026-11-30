using UnityEngine;                      // Librería base de Unity
using UnityEngine.Animations;           // AnimationPlayableUtilities (reproducir un clip sin tocar el Animator Controller)
using UnityEngine.Playables;            // PlayableGraph

// Va en el PlayerArmature, junto a VidaJugador (script de Daniel).
// Cuando la vida llega a 0, el robot hace la animación de morir.
public class MuerteJugador : MonoBehaviour
{
    public AnimationClip animacionMorir;   // Clip de morir (Mixamo "Dying", humanoide)

    private VidaJugador vida;              // La vida del jugador (nos dice si murió)
    private Animator animator;             // El Animator del jugador
    private PlayableGraph grafo;           // "Mini Animator" que reproduce solo el clip de morir
    private bool yaMurio = false;          // Para reproducir la animación una sola vez

    void Start()
    {
        vida = GetComponent<VidaJugador>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // VidaJugador marca EstaMuerto al llegar a 0 (y llama al Game Over)
        if (!yaMurio && vida != null && vida.EstaMuerto) Morir();
    }

    void Morir()
    {
        yaMurio = true;

        // Ya no puede disparar
        ShootController disparo = GetComponentInChildren<ShootController>();
        if (disparo != null) disparo.enabled = false;

        // Reproduce el clip directamente sobre el Animator: tapa a la máquina de estados
        // (quieto/caminar/correr) y se queda en la última pose, tirado en el suelo.
        if (animacionMorir != null && animator != null)
            AnimationPlayableUtilities.PlayClip(animator, animacionMorir, out grafo);
    }

    void OnDestroy()
    {
        if (grafo.IsValid()) grafo.Destroy();   // libera el grafo al reiniciar la escena
    }
}
