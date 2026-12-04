using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuPrincipal : MonoBehaviour
{
    [Tooltip("Nombre de la escena del juego tal como figura en el Build Settings (ej: nivel 1).")]
    [SerializeField] private string escenaJuego = "nivel 1";
    [Tooltip("Opcional: texto donde se muestra el récord guardado con PlayerPrefs.")]
    public TextMeshProUGUI textoRecord;
    [Tooltip("Opcional: fade de música/menú antes de cargar la escena del juego (MenuJuice).")]
    public MenuJuice juice;

    private void Awake()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        MostrarRecord();
    }

    public void Jugar()
    {
        Time.timeScale = 1f;

        // Con MenuJuice asignado, primero hace el fade-out y después carga la escena.
        if (juice != null)
        {
            juice.IniciarTransicion(CargarEscenaJuego);
            return;
        }

        CargarEscenaJuego();
    }

    private void CargarEscenaJuego()
    {
        // 1) Cargamos por nombre de escena (debe estar en el Build Settings).
        if (!string.IsNullOrEmpty(escenaJuego) && Application.CanStreamedLevelBeLoaded(escenaJuego))
        {
            SceneManager.LoadScene(escenaJuego);
            return;
        }

        // 2) Si no se encontró por nombre, probamos con la siguiente escena del Build Settings.
        int indiceEscena = SceneManager.GetActiveScene().buildIndex + 1;

        if (indiceEscena >= 0 && indiceEscena < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(indiceEscena);
            return;
        }

        Debug.LogError("MenuPrincipal: no se encontró la escena del juego en el Build Settings.", this);
    }

    // Lee el récord guardado por GameManager en PlayerPrefs y lo muestra si hay texto asignado.
    private void MostrarRecord()
    {
        if (textoRecord == null)
        {
            return;
        }

        int record = PlayerPrefs.GetInt(GameManager.ClavePuntajeMaximo, 0);
        int killsTotales = PlayerPrefs.GetInt(GameManager.ClaveKillsTotales, 0);
        textoRecord.text = "Récord: " + record + " puntos  -  Abuelas eliminadas: " + killsTotales;
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
