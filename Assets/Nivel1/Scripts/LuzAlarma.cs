using UnityEngine;                      // Librería base de Unity

public class LuzAlarma : MonoBehaviour
{
    public float intensidadMax = 6f;    // Brillo máximo de la luz roja
    public float velocidad = 4f;        // Qué tan rápido sube y baja (parpadeo)

    private Light luz;                  // La luz roja de este objeto
    private float desfase;              // Para que no parpadeen todas a la vez

    void Awake()
    {
        luz = GetComponent<Light>();                 // obtiene la luz
        desfase = Random.value * Mathf.PI * 2f;      // desfase al azar (entre 0 y 2π)
    }

    void Update()
    {
        // Onda seno pasada al rango 0..1 -> la luz sube y baja como una sirena
        float onda = (Mathf.Sin(Time.time * velocidad + desfase) + 1f) * 0.5f;
        luz.intensity = intensidadMax * onda;        // aplica el brillo de este frame
    }
}
