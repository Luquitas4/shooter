using UnityEngine;
using TMPro;
public class vidajugador : MonoBehaviour
{
    public int vida = 5;
    public TextMeshProUGUI textoVida;
    private int vidaMaxima;
    private bool muerto;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vidaMaxima = vida;
        ActualizarTextoVida();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void recibirDaño(int daño)
    {
        if (muerto)
        {
            return;
        }

        vida -= daño;
        ActualizarTextoVida();

        if (vida <= 0)
        {
            muerto = true;
            GameManager gameManager = FindAnyObjectByType<GameManager>();
            if (gameManager != null)
            {
                gameManager.PerderPartida();
            }
        }
    }

    public bool PuedeCurarse()
    {
        return !muerto && vida < vidaMaxima;
    }

    public bool Curar(int cantidad)
    {
        if (!PuedeCurarse() || cantidad <= 0)
        {
            return false;
        }

        vida = Mathf.Min(vida + cantidad, vidaMaxima);
        ActualizarTextoVida();
        return true;
    }

    private void ActualizarTextoVida()
    {
        if (textoVida != null)
        {
            textoVida.text = "Vida: " + Mathf.Max(0, vida);
        }
    }
}
