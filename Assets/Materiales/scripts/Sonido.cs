using UnityEngine;                     // Librería base de Unity

// Utilidad para efectos de sonido importantes (explosiones, ataques).
// AudioSource.PlayClipAtPoint crea un sonido 100% 3D que se apaga mucho con la distancia a la cámara;
// aquí se crea un AudioSource temporal con menos caída por distancia, para que se escuche claro.
public static class Sonido
{
    public static void Reproducir(AudioClip clip, Vector3 posicion, float volumen = 1f, float mezcla3D = 0.35f)
    {
        if (clip == null) return;

        GameObject go = new GameObject("Sonido_" + clip.name);
        go.transform.position = posicion;

        AudioSource fuente = go.AddComponent<AudioSource>();
        fuente.clip = clip;
        fuente.volume = Mathf.Clamp01(volumen);
        fuente.spatialBlend = mezcla3D;            // 0 = se oye igual en todos lados, 1 = totalmente 3D
        fuente.rolloffMode = AudioRolloffMode.Linear;
        fuente.minDistance = 15f;                  // Hasta 15 m se oye a todo volumen
        fuente.maxDistance = 150f;
        fuente.priority = 32;                      // Más prioridad que la música y los pasos
        fuente.Play();

        Object.Destroy(go, clip.length + 0.1f);    // Se borra solo cuando termina el sonido
    }
}
