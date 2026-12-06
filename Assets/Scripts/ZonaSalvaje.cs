using UnityEngine;

// Trigger invisible: al pasar el jugador, tira una probabilidad por enemigo de la lista
// y lo vuelve salvaje. Los enemigos se siguen colocando a mano en la escena (activos y
// con waypoints), esto solo cambia su comportamiento.
public class ZonaSalvaje : MonoBehaviour
{
    [SerializeField] private enemigo[] enemigos;
    [Range(0f, 1f)]
    [SerializeField] private float probabilidadPorEnemigo = 0.25f;
    [SerializeField] private bool soloUnaVez = true;

    private bool activada;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || (soloUnaVez && activada))
        {
            return;
        }

        activada = true;

        if (enemigos == null)
        {
            return;
        }

        foreach (enemigo enemigoDeLaZona in enemigos)
        {
            if (enemigoDeLaZona == null || Random.value > probabilidadPorEnemigo)
            {
                continue;
            }

            enemigoDeLaZona.VolverSalvaje();
        }
    }

    // Pinta el área en la escena para poder ubicar el trigger invisible.
    private void OnDrawGizmosSelected()
    {
        Collider zona = GetComponent<Collider>();

        if (zona == null)
        {
            return;
        }

        Gizmos.color = new Color(1f, 0.3f, 0f, 0.2f);
        Gizmos.DrawCube(zona.bounds.center, zona.bounds.size);
    }
}
