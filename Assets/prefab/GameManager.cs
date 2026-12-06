using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Obligatorio para TextMeshPro
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour

{
    public TextMeshProUGUI textoEnemigos;
    public TextMeshProUGUI textoFinJuego;
    public TextMeshProUGUI textoPuntuacion;
    public TextMeshProUGUI textoMonedas;
    public GameObject cuboMeta;
    public GameObject panelGameOver;
    public GameObject panelVictoria;
    [SerializeField] private GameObject avisoCuracion;
    [SerializeField] private float retrasoFinPartida = 1.2f;
    [SerializeField] private int costeCuracion = 2;
    [SerializeField] private int vidaPorCuracion = 1;
    [SerializeField] private string escenaMenu = "cosa1";
    [Tooltip("Texto del HUD mientras hay una oleada viva.")]
    [SerializeField] private string textoOleada = "¡SOBREVIVE!";

    // Claves de persistencia. MenuPrincipal lee las mismas para mostrar el récord.
    public const string ClavePuntajeMaximo = "PuntajeMaximo";
    public const string ClaveKillsTotales = "KillsTotales";

    private int enemigosRestantes;
    private int enemigosOleada;
    private int kills;
    private bool partidaTerminada;
    public int monedas { get; private set; }
    public int puntuacion { get; private set; }
    public int PuntajeMaximo { get; private set; }

    // true = victoria, false = derrota. La interfaz de juego se suscribe a este evento.
    public event Action<bool> PartidaTerminada;

    // Se dispara cuando muere un enemigo, antes de evaluar si termino la oleada.
    // El spawner de oleadas lo escucha para reponer enemigos a tiempo.
    public event Action EnemigoEliminado;

    public int EnemigosRestantes => enemigosRestantes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;

        // Al entrar desde el menú el mouse queda libre (MenuPrincipal lo libera).
        // Lo volvemos a encerrar acá porque StarterAssetsInputs solo lo hace en OnApplicationFocus.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        enemigo[] enemigos = FindObjectsByType<enemigo>();
        enemigosRestantes = enemigos.Length;

        if (textoEnemigos != null)
        {
            textoEnemigos.text = "Abuelas restantes: " + enemigosRestantes;
        }

        if (cuboMeta != null)
        {
            cuboMeta.SetActive(false);
        }

        if (panelGameOver != null)
        {
            panelGameOver.SetActive(false);
        }

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(false);
        }

        PuntajeMaximo = PlayerPrefs.GetInt(ClavePuntajeMaximo, 0);

        ActualizarTextoPuntuacion();
        ActualizarInterfazMonedas();
    }

    // Update is called once per frame
    void Update()
    {
        if (partidaTerminada)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            IntentarCurarse();
        }
    }
    public void RestarEnemigo(int puntos)
    {
        // Una bala en vuelo puede matar a un enemigo después del final de partida.
        if (partidaTerminada)
        {
            return;
        }

        enemigosRestantes--;
        kills++;
        SumarPuntos(puntos);

        // Contador interno de la oleada: mientras queden abuelas de la oleada vivas
        // la meta no se habilita, aunque el contador general haya llegado a cero.
        if (enemigosOleada > 0)
        {
            enemigosOleada--;
        }

        // Antes de la comprobacion de fin de oleada: si un spawner repone enemigos,
        // el contador vuelve a subir y no se activa la meta ni el aviso de escape.
        EnemigoEliminado?.Invoke();

        if (textoEnemigos != null)
        {
            textoEnemigos.text = enemigosOleada > 0
                ? textoOleada + " Abuelas restantes: " + enemigosRestantes
                : "Abuelas restantes: " + enemigosRestantes;
        }

        if (enemigosRestantes <= 0 && enemigosOleada <= 0)
        {
            if (cuboMeta != null)
            {
                cuboMeta.SetActive(true); // 
            }

            if (textoEnemigos != null)
            {
                textoEnemigos.text = "¡ENTRA AL CUBO PARA ESCAPAR!";
            }
        }
    }

    public void SumarPuntos(int puntos)
    {
        puntuacion += puntos;
        ActualizarTextoPuntuacion();
    }

    public void SumarMonedas(int cantidad)
    {
        monedas += cantidad;
        puntuacion += cantidad;
        ActualizarTextoPuntuacion();
        ActualizarInterfazMonedas();
    }


    // Los spawners avisan aca cuantos enemigos nuevos agregaron, asi siguen contando.
    public void RegistrarEnemigos(int cantidad)
    {
        if (cantidad <= 0 || partidaTerminada)
        {
            return;
        }

        // Se suman al total y al contador interno de la oleada: la meta no se habilita
        // hasta que no quede ninguna abuela de esta oleada viva.
        enemigosRestantes += cantidad;
        enemigosOleada += cantidad;

        if (textoEnemigos != null)
        {
            textoEnemigos.text = textoOleada + " Abuelas restantes: " + enemigosRestantes;
        }

        if (cuboMeta != null)
        {
            cuboMeta.SetActive(false);
        }
    }

    private void IntentarCurarse()
    {
        if (monedas < costeCuracion)
        {
            return;
        }

        vidajugador jugador = FindAnyObjectByType<vidajugador>();
        if (jugador == null || !jugador.Curar(vidaPorCuracion))
        {
            return;
        }

        monedas -= costeCuracion;
        ActualizarInterfazMonedas();
    }

    private void ActualizarInterfazMonedas()
    {
        if (textoMonedas != null)
        {
            textoMonedas.text = "Monedas: " + monedas;
        }

        if (avisoCuracion != null)
        {
            vidajugador jugador = FindAnyObjectByType<vidajugador>();
            bool puedeCurarse = jugador != null && jugador.PuedeCurarse();
            avisoCuracion.SetActive(monedas >= costeCuracion && puedeCurarse);
        }
    }

    private void ActualizarTextoPuntuacion()
    {
        if (textoPuntuacion != null)
        {
            textoPuntuacion.text = "Puntos: " + puntuacion;
        }
    }

    public void GanarPartida()
    {
        TerminarPartida(true);
    }

    public void PerderPartida()
    {
        TerminarPartida(false);
    }

    private void TerminarPartida(bool victoria)
    {
        if (partidaTerminada)
        {
            return;
        }

        partidaTerminada = true;

        GuardarRecord();

        if (textoFinJuego != null)
        {
            textoFinJuego.gameObject.SetActive(true);
            textoFinJuego.text = victoria ? "¡VICTORIA!" : "¡GAME OVER!";
        }

        // Pausamos y liberamos mouse/input en el acto: el panel final aparece con retraso.
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        foreach (PlayerShooting disparo in FindObjectsByType<PlayerShooting>())
        {
            disparo.enabled = false;
        }

        foreach (PlayerInput entrada in FindObjectsByType<PlayerInput>())
        {
            entrada.enabled = false;
        }

        PartidaTerminada?.Invoke(victoria);

        StartCoroutine(MostrarFinDePartida(victoria));
    }

    // Corrutina: espera en tiempo real (la partida está pausada) y muestra el panel final.
    // Un click durante la espera la saltea y muestra el panel al instante.
    private IEnumerator MostrarFinDePartida(bool victoria)
    {
        float restante = retrasoFinPartida;

        while (restante > 0f)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                break;
            }

            yield return new WaitForSecondsRealtime(0.1f);
            restante -= 0.1f;
        }

        GameObject panel = victoria ? panelVictoria : panelGameOver;

        if (panel != null)
        {
            panel.SetActive(true);
        }

        // Sin panel asignado no hay botón que pulsar: volvemos al menú en los dos
        // resultados. Antes solo volvía al perder, así que ganar dejaba la partida trabada.
        if (panel == null)
        {
            VolverAlMenu();
        }
    }

    private void GuardarRecord()
    {
        PuntajeMaximo = Mathf.Max(PuntajeMaximo, puntuacion);
        int killsTotales = PlayerPrefs.GetInt(ClaveKillsTotales, 0) + kills;

        PlayerPrefs.SetInt(ClavePuntajeMaximo, PuntajeMaximo);
        PlayerPrefs.SetInt(ClaveKillsTotales, killsTotales);
        PlayerPrefs.Save();
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }
}
