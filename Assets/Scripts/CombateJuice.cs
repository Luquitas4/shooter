using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// "Juice" de combate: sacudida de cámara, flash rojo de daño y hitmarker en la mira.
// Instancia estática opcional para llamarlo desde cualquier script sin arrastrar referencias.
[DisallowMultipleComponent]
public class CombateJuice : MonoBehaviour
{
    public static CombateJuice Instancia { get; private set; }

    [Header("Cámara")]
    [Tooltip("Transform de la cámara que se sacude. Si queda vacío se usa Camera.main.")]
    [SerializeField] private Transform camara;

    [Header("Flash de daño")]
    [Tooltip("Image roja a pantalla completa del HUD.")]
    [SerializeField] private Image flashDano;
    [SerializeField] private Color colorFlash = new Color(0.8f, 0.05f, 0.05f, 0.45f);
    [Tooltip("Duración del desvanecido del flash.")]
    [SerializeField] private float duracionFlash = 0.28f;

    [Header("Hitmarker")]
    [Tooltip("Image de la cruz de impacto (sobre la mira).")]
    [SerializeField] private Image hitmarker;
    [SerializeField] private Color colorHitmarker = Color.white;
    [Tooltip("Duración del hitmarker.")]
    [SerializeField] private float duracionHitmarker = 0.12f;

    private Vector3 posicionBase;
    private float semilla;
    private float tiempoRestante;
    private float duracionTotal;
    private float intensidadSacudida;
    private bool sacudiendo;
    private Coroutine rutinaFlash;
    private Coroutine rutinaHitmarker;

    private void Awake()
    {
        Instancia = this;

        if (camara == null && Camera.main != null)
        {
            camara = Camera.main.transform;
        }

        semilla = UnityEngine.Random.value * 100f;

        if (flashDano != null)
        {
            flashDano.raycastTarget = false;
            Pintar(flashDano, colorFlash, 0f);
        }

        if (hitmarker != null)
        {
            hitmarker.raycastTarget = false;
            Pintar(hitmarker, colorHitmarker, 0f);
        }
    }

    private void OnDisable()
    {
        if (Instancia == this)
        {
            Instancia = null;
        }

        if (sacudiendo && camara != null)
        {
            camara.localPosition = posicionBase;
        }

        sacudiendo = false;
        tiempoRestante = 0f;
    }

    /// <summary>
    /// Sacude la cámara. <paramref name="intensidad"/> son unidades locales (0.05 - 0.2 se siente bien).
    /// </summary>
    public void SacudirCamara(float intensidad, float duracion)
    {
        if (camara == null || intensidad <= 0f || duracion <= 0f)
        {
            return;
        }

        if (!sacudiendo)
        {
            // Se toma la pose actual como base para no pelear con quien mueva la cámara.
            posicionBase = camara.localPosition;
            sacudiendo = true;
        }

        intensidadSacudida = Mathf.Max(intensidadSacudida, intensidad);
        duracionTotal = Mathf.Max(duracionTotal, duracion);
        tiempoRestante = duracionTotal;
    }

    /// <summary>Flash rojo rápido a pantalla completa (feedback de daño).</summary>
    public void MostrarFlashDano()
    {
        if (flashDano == null)
        {
            return;
        }

        if (rutinaFlash != null)
        {
            StopCoroutine(rutinaFlash);
        }

        rutinaFlash = StartCoroutine(Desvanecer(flashDano, colorFlash, duracionFlash, null));
    }

    /// <summary>Cruz de impacto breve sobre la mira.</summary>
    public void MostrarHitmarker()
    {
        if (hitmarker == null)
        {
            return;
        }

        if (rutinaHitmarker != null)
        {
            StopCoroutine(rutinaHitmarker);
        }

        rutinaHitmarker = StartCoroutine(AnimarHitmarker());
    }

    // La sacudida va en LateUpdate para ganarle a cualquier script que mueva la cámara en Update.
    private void LateUpdate()
    {
        if (!sacudiendo || camara == null)
        {
            return;
        }

        tiempoRestante -= Time.unscaledDeltaTime;

        if (tiempoRestante <= 0f)
        {
            sacudiendo = false;
            duracionTotal = 0f;
            intensidadSacudida = 0f;
            camara.localPosition = posicionBase;
            return;
        }

        // La caída cuadrática hace que se sienta como un golpe y no como un temblor constante.
        float caida = tiempoRestante / duracionTotal;
        float fuerza = intensidadSacudida * caida * caida;

        float t = Time.unscaledTime * 24f;
        float x = (Mathf.PerlinNoise(semilla, t) - 0.5f) * 2f;
        float y = (Mathf.PerlinNoise(semilla + 17.3f, t) - 0.5f) * 2f;

        camara.localPosition = posicionBase + new Vector3(x, y, 0f) * fuerza;
    }

    private IEnumerator Desvanecer(Image imagen, Color colorBase, float duracion, System.Action alTerminar)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            Pintar(imagen, colorBase, colorBase.a * (1f - Mathf.Clamp01(t / duracion)));
            yield return null;
        }

        Pintar(imagen, colorBase, 0f);
        rutinaFlash = null;
        alTerminar?.Invoke();
    }

    private IEnumerator AnimarHitmarker()
    {
        RectTransform rect = hitmarker.rectTransform;
        Vector3 escalaBase = rect.localScale;

        float t = 0f;
        while (t < duracionHitmarker)
        {
            t += Time.unscaledDeltaTime;
            float progreso = Mathf.Clamp01(t / duracionHitmarker);

            // Aparece con un "pop" y se asienta mientras se desvanece.
            Pintar(hitmarker, colorHitmarker, colorHitmarker.a * (1f - progreso));
            rect.localScale = escalaBase * Mathf.Lerp(1.35f, 1f, progreso);
            yield return null;
        }

        Pintar(hitmarker, colorHitmarker, 0f);
        rect.localScale = escalaBase;
        rutinaHitmarker = null;
    }

    // Cambia sólo el alfa, respetando el color configurado en el Inspector.
    private static void Pintar(Image imagen, Color colorBase, float alfa)
    {
        Color color = colorBase;
        color.a = alfa;
        imagen.color = color;
    }
}
