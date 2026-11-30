using UnityEngine;                     // Librería base de Unity
using UnityEngine.AI;                  // Para ubicar a cada enemigo sobre la NavMesh
using System.Collections;              // Para la co-rutina de aparición

// Hace aparecer 'totalEnemigos' enemigos, cada uno en uno de los 'puntosAparicion' elegido al azar
// (en el Nivel 2: 10 enemigos en 5 escotillas). Registra el total en el GameManager desde el inicio,
// para que el nivel no se dé por ganado antes de que aparezcan todos.
public class SpawnerEnemigos : MonoBehaviour
{
    public GameObject prefabEnemigo;       // Assets/Prefab/Enemigo.prefab
    public Transform[] puntosAparicion;    // Las 5 posiciones posibles
    public int totalEnemigos = 10;         // Cuántos enemigos en total
    public float esperaInicial = 2f;       // Segundos antes del primer enemigo
    public float intervalo = 4f;           // Segundos entre un enemigo y el siguiente
    public GameObject efectoAparicion;     // Partículas al aparecer (opcional)
    public AudioClip sonidoAparicion;      // Sonido al aparecer (opcional)

    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RegistrarEnemigo(totalEnemigos);   // Cuenta los 10 desde ya
        StartCoroutine(Aparecer());                                // Co-rutina que los va creando
    }

    IEnumerator Aparecer()
    {
        yield return new WaitForSeconds(esperaInicial);

        for (int i = 0; i < totalEnemigos; i++)
        {
            Transform punto = puntosAparicion[Random.Range(0, puntosAparicion.Length)];   // Punto al azar

            // Busca el punto de la NavMesh más cercano a la escotilla (radio de 3 m)
            Vector3 posicion = punto.position;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(posicion, out hit, 3f, NavMesh.AllAreas)) posicion = hit.position;

            GameObject enemigo = Instantiate(prefabEnemigo, posicion, punto.rotation);
            enemigo.GetComponent<ControlEnemigo>().registradoPorSpawner = true;   // Ya se contó arriba

            if (efectoAparicion != null) Instantiate(efectoAparicion, posicion, Quaternion.identity);
            if (sonidoAparicion != null) AudioSource.PlayClipAtPoint(sonidoAparicion, posicion);

            yield return new WaitForSeconds(intervalo);
        }
    }

    void OnDrawGizmos()                    // Dibuja las escotillas en la vista Scene
    {
        if (puntosAparicion == null) return;
        Gizmos.color = Color.magenta;
        foreach (var p in puntosAparicion) if (p != null) Gizmos.DrawWireSphere(p.position, 1f);
    }
}
