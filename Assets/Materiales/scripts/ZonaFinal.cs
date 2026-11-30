using UnityEngine;                     // Librería base de Unity

// Va en el helipuerto del Nivel 2. Revisa cada frame si el jugador está dentro de la zona
// (una caja de 'tamano' metros centrada en este objeto) y avisa al GameManager al entrar y al salir.
// Se detecta por posición (y no con un trigger) para que funcione aunque el jugador llegue saltando.
public class ZonaFinal : MonoBehaviour
{
    public Vector3 tamano = new Vector3(12f, 4f, 12f);   // Ancho (x), alto (y) y largo (z) de la zona

    private Transform jugador;             // El PlayerArmature (tag "Player")
    private bool dentro = false;           // ¿Estaba dentro en el frame anterior?

    void Start()
    {
        GameObject j = GameObject.FindGameObjectWithTag("Player");
        if (j != null) jugador = j.transform;
    }

    void Update()
    {
        if (jugador == null || GameManager.Instance == null) return;

        // Posición del jugador en las coordenadas de la zona (así la caja puede estar girada)
        Vector3 local = transform.InverseTransformPoint(jugador.position);
        bool ahora = Mathf.Abs(local.x) <= tamano.x / 2f && Mathf.Abs(local.z) <= tamano.z / 2f &&
                     local.y >= -0.5f && local.y <= tamano.y;

        if (ahora && !dentro) GameManager.Instance.JugadorEnZonaFinal();          // Acaba de entrar
        else if (!ahora && dentro) GameManager.Instance.JugadorSalioDeZonaFinal(); // Acaba de salir
        dentro = ahora;
    }

    void OnDrawGizmos()                    // Dibuja la zona en la vista Scene
    {
        Gizmos.color = new Color(0f, 1f, 0.6f, 0.35f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(new Vector3(0f, tamano.y / 2f, 0f), tamano);
    }
}
