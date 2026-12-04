using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Botón "sci-fi": se escala, se corre en X, cambia de color con Color.Lerp y suena al pasar/apretar.
// Las referencias visuales son opcionales; si no hay texto o fondo, anima sólo lo que exista.
[DisallowMultipleComponent]
public class BotonTactico : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Referencias visuales (opcionales)")]
    [Tooltip("RectTransform que se mueve y escala. Si queda vacío se usa este mismo objeto.")]
    [SerializeField] private RectTransform contenido;
    [Tooltip("Fondo del botón (Image).")]
    [SerializeField] private Image fondo;
    [Tooltip("Texto del botón (TextMeshPro).")]
    [SerializeField] private TextMeshProUGUI texto;
    [Tooltip("AudioSource para los sonidos. Si queda vacío se usa el de este objeto.")]
    [SerializeField] private AudioSource fuenteAudio;

    [Header("Movimiento")]
    [SerializeField] private float escalaNormal = 1f;
    [SerializeField] private float escalaHover = 1.07f;
    [SerializeField] private float escalaPulsado = 0.96f;
    [Tooltip("Desplazamiento en X al pasar el mouse (estilo HUD).")]
    [SerializeField] private float desplazamientoHover = 14f;
    [Tooltip("Desplazamiento en X mientras está apretado.")]
    [SerializeField] private float desplazamientoPulsado = 22f;
    [Tooltip("Qué tan rápido alcanza el estado objetivo. Más alto = más seco.")]
    [SerializeField] private float suavizado = 14f;

    [Header("Colores")]
    [Tooltip("Si está activo, toma los colores actuales del fondo y del texto como estado normal.")]
    [SerializeField] private bool usarColoresActualesComoNormal = true;
    [SerializeField] private Color fondoNormal = new Color(1f, 1f, 1f, 0.08f);
    [SerializeField] private Color fondoHover = new Color(0.35f, 0.9f, 1f, 0.35f);
    [SerializeField] private Color fondoPulsado = new Color(0.6f, 0.95f, 1f, 0.55f);
    [SerializeField] private Color textoNormal = Color.white;
    [SerializeField] private Color textoHover = new Color(0.45f, 1f, 1f, 1f);

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoHover;
    [SerializeField] private AudioClip sonidoClick;
    [Range(0f, 1f)]
    [SerializeField] private float volumenSonidos = 0.7f;

    private Vector2 posicionBase;
    private Vector2 posicionObjetivo;
    private float escalaObjetivo;
    private Color fondoObjetivo;
    private Color textoObjetivo;
    private bool hover;

    private void Awake()
    {
        if (contenido == null)
        {
            contenido = transform as RectTransform;
        }

        if (fuenteAudio == null)
        {
            fuenteAudio = GetComponent<AudioSource>();
        }

        if (usarColoresActualesComoNormal)
        {
            if (fondo != null)
            {
                fondoNormal = fondo.color;
            }

            if (texto != null)
            {
                textoNormal = texto.color;
            }
        }

        if (contenido != null)
        {
            posicionBase = contenido.anchoredPosition;
        }

        posicionObjetivo = posicionBase;
        escalaObjetivo = escalaNormal;
        fondoObjetivo = fondoNormal;
        textoObjetivo = textoNormal;
    }

    private void OnDisable()
    {
        // Evita que quede "pegado" en hover si el menú se oculta con el mouse encima.
        hover = false;
        AplicarEstado(false);

        if (contenido != null)
        {
            contenido.anchoredPosition = posicionBase;
            contenido.localScale = new Vector3(escalaNormal, escalaNormal, 1f);
        }

        if (fondo != null)
        {
            fondo.color = fondoNormal;
        }

        if (texto != null)
        {
            texto.color = textoNormal;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hover = true;
        AplicarEstado(false);
        Reproducir(sonidoHover);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hover = false;
        AplicarEstado(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        AplicarEstado(true);
        Reproducir(sonidoClick);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        AplicarEstado(false);
    }

    private void Update()
    {
        // Interpolación exponencial: independiente del framerate.
        float k = 1f - Mathf.Exp(-suavizado * Time.unscaledDeltaTime);

        if (contenido != null)
        {
            contenido.anchoredPosition = Vector2.Lerp(contenido.anchoredPosition, posicionObjetivo, k);

            float escalaActual = contenido.localScale.x;
            float escala = Mathf.Lerp(escalaActual, escalaObjetivo, k);
            contenido.localScale = new Vector3(escala, escala, 1f);
        }

        if (fondo != null)
        {
            fondo.color = Color.Lerp(fondo.color, fondoObjetivo, k);
        }

        if (texto != null)
        {
            texto.color = Color.Lerp(texto.color, textoObjetivo, k);
        }
    }

    private void AplicarEstado(bool pulsado)
    {
        escalaObjetivo = pulsado ? escalaPulsado : (hover ? escalaHover : escalaNormal);

        float desplazamiento = pulsado ? desplazamientoPulsado : (hover ? desplazamientoHover : 0f);
        posicionObjetivo = posicionBase + new Vector2(desplazamiento, 0f);

        fondoObjetivo = pulsado ? fondoPulsado : (hover ? fondoHover : fondoNormal);
        textoObjetivo = (hover || pulsado) ? textoHover : textoNormal;
    }

    private void Reproducir(AudioClip clip)
    {
        if (clip == null || fuenteAudio == null)
        {
            return;
        }

        fuenteAudio.PlayOneShot(clip, volumenSonidos);
    }
}
