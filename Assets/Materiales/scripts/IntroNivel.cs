using UnityEngine;                     // Librería base de Unity
using UnityEngine.UI;                  // Image, CanvasScaler
using TMPro;                           // Textos TextMeshPro
using System.Collections;              // Co-rutina del fundido

// Texto de contexto al empezar un nivel (la historia del robot que escapa).
// Se pone en un GameObject vacío de la escena: arma su propio Canvas, aparece con un fundido,
// se queda unos segundos y desaparece solo. No pausa el juego.
public class IntroNivel : MonoBehaviour
{
    [Header("Texto")]
    public string titulo = "NIVEL 1 · LA LÍNEA";
    [TextArea(3, 6)] public string historia = "Escribe aquí el contexto del nivel.";

    [Header("Tiempos (segundos)")]
    public float fundido = 1f;             // Lo que tarda en aparecer y en desaparecer
    public float duracion = 7f;            // Lo que se queda en pantalla

    [Header("Estilo")]
    public Color colorTitulo = new Color(0f, 1f, 1f);
    public Color colorTexto = new Color(0.85f, 0.9f, 1f);
    public Material materialTexto;         // Opcional: Assets/Materiales/Texto_HUD.mat (el del HUD)

    private CanvasGroup grupo;             // Controla la transparencia de todo el panel

    void Start()
    {
        CrearPanel();
        StartCoroutine(Mostrar());
    }

    void CrearPanel()
    {
        // Canvas propio, por encima del HUD
        var canvasGo = new GameObject("IntroCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var escala = canvasGo.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        escala.matchWidthOrHeight = 0.5f;
        grupo = canvasGo.GetComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.blocksRaycasts = false;      // No bloquea el mouse

        // Franja oscura en el centro de la pantalla
        var franja = new GameObject("Franja", typeof(RectTransform), typeof(Image));
        franja.transform.SetParent(canvasGo.transform, false);
        var rf = franja.GetComponent<RectTransform>();
        rf.anchorMin = new Vector2(0f, 0.5f); rf.anchorMax = new Vector2(1f, 0.5f);
        rf.sizeDelta = new Vector2(0f, 330f); rf.anchoredPosition = new Vector2(0f, 60f);
        franja.GetComponent<Image>().color = new Color(0.02f, 0.03f, 0.08f, 0.82f);

        Texto("Titulo", franja.transform, titulo, 64, colorTitulo, new Vector2(0f, 95f), 90f);
        Texto("Historia", franja.transform, historia, 34, colorTexto, new Vector2(0f, -45f), 200f);
    }

    void Texto(string nombre, Transform padre, string contenido, float tam, Color color, Vector2 pos, float alto)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(padre, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1500f, alto); rt.anchoredPosition = pos;
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = contenido; t.fontSize = tam; t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        if (materialTexto != null) t.fontSharedMaterial = materialTexto;
    }

    IEnumerator Mostrar()                  // Co-rutina: aparece, espera y desaparece
    {
        for (float t = 0f; t < fundido; t += Time.deltaTime) { grupo.alpha = t / fundido; yield return null; }
        grupo.alpha = 1f;
        yield return new WaitForSeconds(duracion);
        for (float t = 0f; t < fundido; t += Time.deltaTime) { grupo.alpha = 1f - t / fundido; yield return null; }
        grupo.alpha = 0f;
        Destroy(grupo.gameObject);         // Ya no se necesita
    }
}
