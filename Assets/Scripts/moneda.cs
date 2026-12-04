using UnityEngine;

public class moneda : MonoBehaviour
{
    [SerializeField] private int puntos = 1;
    private bool recogida;

    private void OnTriggerEnter(Collider other)
    {
        if (recogida || other.GetComponentInParent<vidajugador>() == null)
        {
            return;
        }

        GameManager gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogError("No se encontró un GameManager para sumar la moneda.", this);
            return;
        }

        recogida = true;
        gameManager.SumarMonedas(puntos);
        Destroy(gameObject);
    }
}
