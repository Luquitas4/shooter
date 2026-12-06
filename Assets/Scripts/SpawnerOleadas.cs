using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Coloca enemigos en la posicion de este objeto cuando ya no queda ninguno vivo en la escena.
// La lista es configurable: prefab, cuantos salen y con que probabilidad salen "salvajes".
public class SpawnerOleadas : MonoBehaviour
{
    [System.Serializable]
    public class EntradaEnemigo
    {
        public GameObject prefab;
        [Range(0, 10)] public int cantidad = 1;
        [Range(0f, 1f)] public float probabilidadSalvaje = 0f;
    }

    [Header("Enemigos a spawnear")]
    [SerializeField] private List<EntradaEnemigo> enemigos = new List<EntradaEnemigo>();

    [Tooltip("Radio alrededor de este objeto donde aparecen. Se apoya sobre el NavMesh.")]
    [SerializeField] private float radioSpawn = 2f;

    [Tooltip("Cuantas oleadas puede largar este spawner. 0 = sin limite.")]
    [SerializeField] private int oleadas = 1;

    [Tooltip("Si esta tildado, la primera oleada sale al iniciar la partida en vez de esperar a que maten a todas.")]
    [SerializeField] private bool spawnearAlInicio = false;

    private GameManager gameManager;
    private int oleadasSpawneadas;
    private bool avisoNavMeshMostrado;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager == null)
        {
            Debug.LogWarning("SpawnerOleadas necesita un GameManager en la escena para llevar la cuenta.", this);
            enabled = false;
            return;
        }

        gameManager.EnemigoEliminado += RevisarOleada;

        // Un frame de espera: asi GameManager.Start ya conto los enemigos que estan en la escena
        // y no sumamos dos veces los de esta oleada.
        StartCoroutine(RevisarAlArrancar());
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.EnemigoEliminado -= RevisarOleada;
        }
    }

    private IEnumerator RevisarAlArrancar()
    {
        yield return null;

        if (spawnearAlInicio || gameManager.EnemigosRestantes <= 0)
        {
            SpawnearOleada();
        }
    }

    // GameManager avisa aca antes de decidir si la oleada termino.
    private void RevisarOleada()
    {
        if (gameManager == null || gameManager.EnemigosRestantes > 0)
        {
            return;
        }

        SpawnearOleada();
    }

    private void SpawnearOleada()
    {
        if (enemigos == null || enemigos.Count == 0)
        {
            return;
        }

        if (oleadas > 0 && oleadasSpawneadas >= oleadas)
        {
            return;
        }

        int spawnados = 0;

        foreach (EntradaEnemigo entrada in enemigos)
        {
            if (entrada == null || entrada.prefab == null)
            {
                continue;
            }

            for (int i = 0; i < entrada.cantidad; i++)
            {
                if (SpawnearEnemigo(entrada.prefab, entrada.probabilidadSalvaje))
                {
                    spawnados++;
                }
            }
        }

        if (spawnados == 0)
        {
            return;
        }

        oleadasSpawneadas++;
        gameManager.RegistrarEnemigos(spawnados);

        Debug.Log(name + ": oleada " + oleadasSpawneadas + " con " + spawnados + " enemigos.", this);
    }

    private bool SpawnearEnemigo(GameObject prefab, float probabilidadSalvaje)
    {
        if (!BuscarPuntoDeSpawn(out Vector3 posicion))
        {
            return false;
        }

        GameObject instancia = Instantiate(prefab, posicion, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
        enemigo enemigoInstanciado = instancia.GetComponent<enemigo>();

        // VolverSalvaje solo cambia el estado: velocidad y color los aplica el Start del enemigo,
        // asi que se puede llamar apenas se instancia sin esperar un frame.
        if (enemigoInstanciado != null && Random.value < probabilidadSalvaje)
        {
            enemigoInstanciado.VolverSalvaje();
        }

        return true;
    }

    private bool BuscarPuntoDeSpawn(out Vector3 posicion)
    {
        Vector3 candidato = transform.position;

        if (radioSpawn > 0f)
        {
            Vector2 desplazamiento = Random.insideUnitCircle * radioSpawn;
            candidato += new Vector3(desplazamiento.x, 0f, desplazamiento.y);
        }

        if (NavMesh.SamplePosition(candidato, out NavMeshHit impacto, radioSpawn + 1f, NavMesh.AllAreas))
        {
            posicion = impacto.position;
            return true;
        }

        posicion = transform.position;

        if (!avisoNavMeshMostrado)
        {
            avisoNavMeshMostrado = true;
            Debug.LogWarning("SpawnerOleadas: no hay NavMesh cerca de este spawner, los enemigos no van a poder moverse.", this);
        }

        return false;
    }

    // Dibuja el radio de spawn en la escena.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.55f, 0f);
        Gizmos.DrawWireSphere(transform.position, radioSpawn);
    }
}