using UnityEngine;                     // Librería base de Unity

// Plataforma que va y vuelve entre su posición inicial y un desplazamiento (recorrido).
// Si el jugador está parado encima, lo lleva con ella moviendo su CharacterController
// (el CharacterController no se "pega" solo a un piso que se mueve).
public class PlataformaMovil : MonoBehaviour
{
    [Header("Movimiento")]
    public Vector3 recorrido = new Vector3(8f, 0f, 0f);  // Cuánto se desplaza desde el punto inicial (en metros)
    public float duracion = 4f;            // Segundos que tarda en ir de un extremo al otro
    public float pausaEnExtremos = 0.8f;   // Segundos que se queda quieta en cada extremo

    [Header("Detección del jugador")]
    public float alturaDeteccion = 0.6f;   // Hasta qué altura sobre la placa se considera "parado encima"

    private Vector3 puntoA;                // Posición inicial
    private Vector3 puntoB;                // Posición final (puntoA + recorrido)
    private Collider piso;                 // Collider de la placa (donde se para el jugador)
    private Transform jugador;             // El PlayerArmature (tag "Player")
    private CharacterController control;   // Su CharacterController

    void Start()
    {
        puntoA = transform.position;
        puntoB = puntoA + recorrido;
        piso = GetComponentInChildren<Collider>();

        GameObject j = GameObject.FindGameObjectWithTag("Player");
        if (j != null) { jugador = j.transform; control = j.GetComponent<CharacterController>(); }
    }

    void Update()
    {
        // ¿El jugador está parado sobre la placa ANTES de moverla?
        bool encima = JugadorEncima();
        Vector3 anterior = transform.position;

        // Ciclo completo = ir + pausa + volver + pausa. Mathf.Repeat da el tiempo dentro del ciclo.
        float ciclo = 2f * (duracion + pausaEnExtremos);
        float t = Mathf.Repeat(Time.time, ciclo);
        float avance;                                           // 0 = puntoA, 1 = puntoB
        if (t < duracion) avance = t / duracion;                                     // yendo
        else if (t < duracion + pausaEnExtremos) avance = 1f;                        // pausa en B
        else if (t < 2f * duracion + pausaEnExtremos) avance = 1f - (t - duracion - pausaEnExtremos) / duracion;  // volviendo
        else avance = 0f;                                                            // pausa en A

        avance = Mathf.SmoothStep(0f, 1f, avance);              // Arranca y frena suave
        transform.position = Vector3.Lerp(puntoA, puntoB, avance);
        Physics.SyncTransforms();                               // El collider se actualiza YA (no en el próximo paso de física)

        // Lleva al jugador: lo traslada lo mismo que se movió la plataforma en este frame.
        // Se mueve el transform directamente (no con CharacterController.Move) para que el choque
        // con el borde de la placa no lo desvíe de lado; luego se sincroniza la física.
        Vector3 delta = transform.position - anterior;
        if (encima && control != null && control.enabled && delta != Vector3.zero)
        {
            jugador.position += delta;
            Physics.SyncTransforms();
        }
    }

    bool JugadorEncima()                   // El jugador está dentro del área de la placa y justo sobre ella
    {
        if (jugador == null || piso == null) return false;
        Bounds b = piso.bounds;
        Vector3 p = jugador.position;      // Posición de los pies del PlayerArmature
        bool dentro = p.x > b.min.x - 0.2f && p.x < b.max.x + 0.2f && p.z > b.min.z - 0.2f && p.z < b.max.z + 0.2f;
        float altura = p.y - b.max.y;
        return dentro && altura > -0.3f && altura < alturaDeteccion;
    }

    void OnDrawGizmos()                    // Dibuja el recorrido en la vista Scene (solo en el Editor)
    {
        Vector3 inicio = Application.isPlaying ? puntoA : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(inicio, inicio + recorrido);
        Gizmos.DrawWireCube(inicio + recorrido, Vector3.one * 0.5f);
    }
}
