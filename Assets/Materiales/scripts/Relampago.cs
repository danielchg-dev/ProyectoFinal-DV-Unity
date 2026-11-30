using UnityEngine;                     // Librería base de Unity
using System.Collections;              // Para la co-rutina

// Va en la luz direccional ("Luna") del Nivel 2. Cada cierto tiempo al azar hace un destello
// doble, como un relámpago de tormenta, y luego vuelve a la intensidad normal.
[RequireComponent(typeof(Light))]
public class Relampago : MonoBehaviour
{
    public float esperaMinima = 6f;        // Segundos mínimos entre relámpagos
    public float esperaMaxima = 14f;       // Segundos máximos entre relámpagos
    public float intensidadDestello = 3f;  // Intensidad de la luz durante el destello
    public AudioClip sonidoTrueno;         // Trueno (opcional)

    private Light luz;
    private float intensidadNormal;

    void Start()
    {
        luz = GetComponent<Light>();
        intensidadNormal = luz.intensity;
        StartCoroutine(Tormenta());        // Co-rutina que se repite mientras dure el nivel
    }

    IEnumerator Tormenta()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(esperaMinima, esperaMaxima));

            luz.intensity = intensidadDestello;            // Primer destello
            yield return new WaitForSeconds(0.07f);
            luz.intensity = intensidadNormal;
            yield return new WaitForSeconds(0.12f);
            luz.intensity = intensidadDestello * 0.7f;     // Segundo destello, más débil
            yield return new WaitForSeconds(0.1f);
            luz.intensity = intensidadNormal;

            if (sonidoTrueno != null)
                AudioSource.PlayClipAtPoint(sonidoTrueno, Camera.main.transform.position, 0.6f);
        }
    }
}
