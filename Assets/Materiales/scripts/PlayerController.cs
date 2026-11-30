using UnityEngine;                         // Librería base de Unity
using TMPro;                               // Para el texto TextMeshPro

public class playerController : MonoBehaviour
{
    private Rigidbody rb;                   // El Rigidbody del jugador (física)
    private InputSystem_Actions controls;   // El sistema de input (nuevo Input System)
    private Vector2 moveInput;              // Guarda la dirección de movimiento leída del input
    public float speed;                     // Velocidad de movimiento (se ajusta en el Inspector)
    private int contador;                   // Contador de coleccionables
    public TextMeshProUGUI textCounter;     // Texto UI donde se muestra el contador
    public GameObject power;                // Objeto de power (lo tenías de antes)

    void Start()                            // Se ejecuta una vez al empezar
    {
        rb = GetComponent<Rigidbody>();     // Obtiene el Rigidbody de este objeto
        contador = 0;                       // Inicia el contador en 0
        textCounter.text = "Contador: " + contador.ToString();  // Muestra el contador inicial
    }

    void Update()                           // Se ejecuta cada frame (vacío por ahora)
    {

    }

    void FixedUpdate()                      // Se ejecuta en cada paso de física (para mover con fuerzas)
    {
        Vector3 movement = new Vector3(moveInput.x, 0.0f, moveInput.y);  // Dirección en el plano (X y Z)
        rb.AddForce(movement * speed);      // Empuja al jugador en esa dirección
    }

    void Awake()                            // Se ejecuta una vez, antes de Start

    {
        controls = new InputSystem_Actions();   // Crea el sistema de input
        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();  // Al mover: lee la dirección
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;              // Al soltar: dirección a cero
    }

    void OnEnable()                         // Al activarse el objeto
    {
        controls.Enable();                  // Enciende el input (Player + UI)
    }

    void OnDisable()                        // Al desactivarse el objeto
    {
        controls.Disable();                 // Apaga TODO el input (Player + UI) -> evita la advertencia
    }

    void OnDestroy()                        // Al destruirse el objeto (ej. al reiniciar la escena)
    {
        controls.Dispose();                 // Libera el Input System de memoria (evita la fuga)
    }

    void OnTriggerEnter(Collider other)     // Cuando el jugador choca con un trigger
    {
        if (other.gameObject.CompareTag("Collectable"))  // Si es un coleccionable
        {
            contador++;                                       // Suma 1 al contador
            textCounter.text = "Contador: " + contador.ToString();  // Actualiza el texto
            other.gameObject.SetActive(false);                // Oculta el coleccionable recogido
        }
    }
}