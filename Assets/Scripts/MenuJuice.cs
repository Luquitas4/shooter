using System;
using System.Collections;
using UnityEngine;

// "Game feel" del menú: música con fade, aparición del Canvas y una cámara que respira.
// Todo se configura desde el Inspector y es opcional: si falta una referencia, ese efecto se ignora.
[DisallowMultipleComponent]
public class MenuJuice : MonoBehaviour
{
    [Header("Música de fondo")]
    [Tooltip("Clip de música (arrastrá acá el .ogg). Si no hay AudioSource en el objeto, se crea solo.")]
    [SerializeField] private AudioClip clipMusica;
    [Tooltip("AudioSource de la música del menú. Si queda vacío, se usa el AudioSource de este mismo objeto.")]
    [SerializeField] private AudioSource musica;
    [Range(0f, 1f)]
    [Tooltip("Volumen final al que llega el fade-in (el fade-in arranca siempre desde 0).")]
    [SerializeField] private float volumenFinal = 0.6f;
    [Tooltip("Duración del fade-in al cargar el menú.")]
    [SerializeField] private float duracionFadeIn = 1.5f;
    [Tooltip("Duración del fade-out al cambiar de escena.")]
    [SerializeField] private float duracionFadeOut = 0.3f;

    [Header("Aparición del menú")]
    [Tooltip("CanvasGroup del menú. Se oculta y aparece con un fade de opacidad.")]
    [SerializeField] private CanvasGroup grupoMenu;
    [Tooltip("Duración del fade de aparición del menú.")]
    [SerializeField] private float duracionFadeMenu = 0.8f;

    [Header("Cámara viva")]
    [Tooltip("Cámara del menú. Si queda vacía se usa Camera.main.")]
    [SerializeField] private Transform camaraMenu;
    [Tooltip("Cuánto se mueve la cámara en unidades locales. Valores chicos: 0.05 - 0.3.")]
    [SerializeField] private float amplitudTraslacion = 0.12f;
    [Tooltip("Velocidad del movimiento. Valores chicos = deriva lenta.")]
    [SerializeField] private float velocidadTraslacion = 0.25f;
    [Tooltip("Grados de rotación ambiental.")]
    [SerializeField] private float amplitudRotacion = 1f;
    [SerializeField] private float velocidadRotacion = 0.18f;

    private Vector3 posicionBase;
    private Quaternion rotacionBase;
    private float semillaA;
    private float semillaB;
    private Coroutine rutinaMusica;
    private Coroutine rutinaCanvas;
    private bool transicionando;

    private void Awake()
    {
        if (musica == null)
        {
            musica = GetComponent<AudioSource>();
        }

        // Si sólo asignaron el clip, creamos el AudioSource. Antes, sin AudioSource,
        // la música quedaba muda sin ningún error en consola (parecía que Unity ignoraba el .ogg).
        if (musica == null && clipMusica != null)
        {
            musica = gameObject.AddComponent<AudioSource>();
        }

        if (musica != null)
        {
            if (musica.clip == null)
            {
                musica.clip = clipMusica;
            }

            if (musica.clip != null)
            {
                musica.loop = true;
                musica.playOnAwake = false;
                musica.volume = 0f;
                musica.Play();
            }
            else
            {
                Debug.LogWarning("MenuJuice: no hay Audio Clip asignado, la música del menú no va a sonar.", this);
            }
        }

        if (grupoMenu != null)
        {
            grupoMenu.alpha = 0f;
            grupoMenu.interactable = false;
            grupoMenu.blocksRaycasts = false;
        }

        if (camaraMenu == null && Camera.main != null)
        {
            camaraMenu = Camera.main.transform;
        }

        if (camaraMenu != null)
        {
            posicionBase = camaraMenu.localPosition;
            rotacionBase = camaraMenu.localRotation;
        }

        semillaA = UnityEngine.Random.value * 100f;
        semillaB = UnityEngine.Random.value * 100f;
    }

    private void Start()
    {
        IniciarFadeMusica(volumenFinal, duracionFadeIn);

        if (grupoMenu != null)
        {
            if (rutinaCanvas != null)
            {
                StopCoroutine(rutinaCanvas);
            }

            rutinaCanvas = StartCoroutine(FadeCanvas(grupoMenu.alpha, 1f, duracionFadeMenu));
        }
    }

    // Movimiento ambiental muy sutil: ruido Perlin sobre la pose base, sin pisar el gameplay.
    private void Update()
    {
        if (camaraMenu == null)
        {
            return;
        }

        float t = Time.unscaledTime;

        float x = (Mathf.PerlinNoise(semillaA, t * velocidadTraslacion) - 0.5f) * 2f;
        float y = (Mathf.PerlinNoise(semillaA + 13.7f, t * velocidadTraslacion) - 0.5f) * 2f;
        camaraMenu.localPosition = posicionBase + new Vector3(x * amplitudTraslacion, y * amplitudTraslacion, 0f);

        float rx = (Mathf.PerlinNoise(semillaB, t * velocidadRotacion) - 0.5f) * 2f;
        float ry = (Mathf.PerlinNoise(semillaB + 27.3f, t * velocidadRotacion) - 0.5f) * 2f;
        camaraMenu.localRotation = rotacionBase * Quaternion.Euler(ry * amplitudRotacion, rx * amplitudRotacion, 0f);
    }

    /// <summary>
    /// Fade-out rápido de música y menú, y después ejecuta <paramref name="alTerminar"/>.
    /// Pensado para llamarse justo antes de SceneManager.LoadScene.
    /// </summary>
    public void IniciarTransicion(Action alTerminar)
    {
        if (transicionando)
        {
            return;
        }

        transicionando = true;
        StartCoroutine(Transicion(alTerminar));
    }

    private IEnumerator Transicion(Action alTerminar)
    {
        IniciarFadeMusica(0f, duracionFadeOut);

        if (grupoMenu != null)
        {
            if (rutinaCanvas != null)
            {
                StopCoroutine(rutinaCanvas);
            }

            rutinaCanvas = StartCoroutine(FadeCanvas(grupoMenu.alpha, 0f, duracionFadeOut));
        }

        yield return new WaitForSecondsRealtime(duracionFadeOut);

        alTerminar?.Invoke();
    }

    private void IniciarFadeMusica(float hasta, float duracion)
    {
        if (musica == null)
        {
            return;
        }

        if (rutinaMusica != null)
        {
            StopCoroutine(rutinaMusica);
        }

        rutinaMusica = StartCoroutine(FadeMusica(musica.volume, hasta, duracion));
    }

    private IEnumerator FadeMusica(float desde, float hasta, float duracion)
    {
        if (duracion <= 0f)
        {
            musica.volume = hasta;
        }
        else
        {
            float t = 0f;
            while (t < duracion)
            {
                t += Time.unscaledDeltaTime;
                musica.volume = Mathf.Lerp(desde, hasta, Mathf.Clamp01(t / duracion));
                yield return null;
            }

            musica.volume = hasta;
        }

        rutinaMusica = null;
    }

    private IEnumerator FadeCanvas(float desde, float hasta, float duracion)
    {
        if (duracion <= 0f)
        {
            grupoMenu.alpha = hasta;
        }
        else
        {
            float t = 0f;
            while (t < duracion)
            {
                t += Time.unscaledDeltaTime;
                grupoMenu.alpha = Mathf.Lerp(desde, hasta, Mathf.Clamp01(t / duracion));
                yield return null;
            }

            grupoMenu.alpha = hasta;
        }

        // Sólo se puede clickear cuando el menú está (casi) visible.
        bool interactuable = hasta >= 0.99f;
        grupoMenu.interactable = interactuable;
        grupoMenu.blocksRaycasts = interactuable;
        rutinaCanvas = null;
    }
}
