using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

public class enemigo : MonoBehaviour
{
    private NavMeshAgent agent;

    private CapsuleCollider collider;
    public int vida = 3;
    public Animator Animator;
    public float ataqueporsegundo = 1f;
    private float proximoataque = 0f;
    [SerializeField] private float velocidad = 3f;
    public Transform player;
    [SerializeField] private Estadoenemigo estado = Estadoenemigo.patrullando;
    public Transform[] waypoints;
    [SerializeField] private Transform grupoWaypoints;
    private int currentWaypointIndex = 0;
    private float tiemposinveraljugador = 5f;
    public float tiempoMaximoSinVerJugador = 5f;
    [SerializeField] private float distanciaray = 10f;
    [SerializeField] private float alturaojos= 2f;
    [SerializeField] private float alturaObjetivoJugador = 1f;
    [SerializeField] private float bufovelocidad = 1f;
    [SerializeField] private Renderer rendererEnemigo;
    [SerializeField] private Color colorSalvaje = Color.black;
    [SerializeField] private GameObject prefabMoneda;
    [Range(0f, 1f)]
    [SerializeField] private float probabilidadMoneda = 0.8f;
    [Min(1)]
    [SerializeField] private int cantidadMonedas = 5;
    [SerializeField] private float alturaSpawnMoneda = 1f;
    [SerializeField] private float separacionMonedas = 0.25f;
    private int vidaMaxima;
    private Estadoenemigo estadoAnterior;
    private Color colorOriginal;
    private bool mitadVidaActivada;
    private bool vidaBajaActivada;
    private bool muerto;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        collider = GetComponent<CapsuleCollider>();
        agent.speed = velocidad;
        vidaMaxima = vida;

        if (rendererEnemigo == null)
        {
            rendererEnemigo = GetComponentInChildren<Renderer>();
        }

        if (rendererEnemigo != null)
        {
            colorOriginal = rendererEnemigo.material.color;
        }

        estadoAnterior = estado;
        ProcesarEntradaEstado();

        if (grupoWaypoints != null)
        {
            Transform[] transformsDelGrupo = grupoWaypoints.GetComponentsInChildren<Transform>(true);
            int cantidadWaypoints = 0;

            foreach (Transform transformDelGrupo in transformsDelGrupo)
            {
                if (transformDelGrupo != grupoWaypoints)
                {
                    cantidadWaypoints++;
                }
            }

            waypoints = new Transform[cantidadWaypoints];
            int indiceWaypoint = 0;

            foreach (Transform transformDelGrupo in transformsDelGrupo)
            {
                if (transformDelGrupo != grupoWaypoints)
                {
                    waypoints[indiceWaypoint] = transformDelGrupo;
                    indiceWaypoint++;
                }
            }
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogError("El enemigo no tiene waypoints asignados.", this);
            enabled = false;
            return;
        }

    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit raycaster;

        if (estado != estadoAnterior)
        {
            ProcesarEntradaEstado();
            estadoAnterior = estado;
        }

        switch (estado)
        {
            case Estadoenemigo.patrullando:
                agent.SetDestination(waypoints[currentWaypointIndex].position);
                if (!agent.pathPending && agent.remainingDistance < 0.5f)
                {
                    currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
                }
                if (JugadorVisible(10f, out raycaster))
                {
                    estado = Estadoenemigo.venipaacapibe;

                    Debug.Log("Jugador detectado, cambiando a estado de persecución.");
                    tiemposinveraljugador = 0f;
                }

                break;
            case Estadoenemigo.venipaacapibe:
                if (player != null)
                {



                    float distancia = Vector3.Distance(transform.position, player.position);
                    if (vida > 0 && distancia <= 2f && Time.time >= proximoataque)
                    {
                        proximoataque = Time.time + 1f / ataqueporsegundo;
                        player.GetComponent<vidajugador>().recibirDaño(1);
                        Animator.SetTrigger("atacado");
                    }
                    if (agent.enabled && player != null)
                    {
                        agent.SetDestination(player.position);
                    }


                }
                if (JugadorVisible(distanciaray, out raycaster))
                {
                    tiemposinveraljugador = 0f;

                }
                else
                {
                    tiemposinveraljugador += Time.deltaTime;
                    if (tiemposinveraljugador >= tiempoMaximoSinVerJugador)
                    {
                        estado = Estadoenemigo.patrullando;
                        tiemposinveraljugador = 0f;
                    }
                }
                break;
            case Estadoenemigo.salvaje:
                if (player != null)
                {



                    float distancia = Vector3.Distance(transform.position, player.position);
                    if (vida > 0 && distancia <= 2f && Time.time >= proximoataque)
                    {
                        proximoataque = Time.time + 1f / ataqueporsegundo;
                        player.GetComponent<vidajugador>().recibirDaño(1);
                        Animator.SetTrigger("atacado");
                    }
                    if (agent.enabled && player != null)
                    {
                        agent.SetDestination(player.position);
                    }

                }
                break;
        }
    }

    private void ProcesarEntradaEstado()
    {
        ActualizarColorEstado();

        switch (estado)
        {
            case Estadoenemigo.patrullando:
                agent.speed = velocidad;
                Animator.SetTrigger("patrullando");
                break;

            case Estadoenemigo.venipaacapibe:
                agent.speed = velocidad;
                Animator.SetTrigger("persecucion");
                break;

            case Estadoenemigo.salvaje:
                agent.speed = velocidad + bufovelocidad;
                Animator.SetTrigger("bufado");
                break;
        }
    }

    private void ActualizarColorEstado()
    {
        if (rendererEnemigo == null)
        {
            return;
        }

        rendererEnemigo.material.color = estado == Estadoenemigo.salvaje
            ? colorSalvaje
            : colorOriginal;
    }

    private bool JugadorVisible(float distanciaMaxima, out RaycastHit raycaster)
    {
        raycaster = new RaycastHit();

        if (player == null)
        {
            return false;
        }

        Vector3 origenRayo = transform.position + Vector3.up * alturaojos;
        Vector3 objetivoRayo = player.position + Vector3.up * alturaObjetivoJugador;
        Vector3 direccionRayo = objetivoRayo - origenRayo;
        Vector3 direccionNormalizada = direccionRayo.normalized;

        bool impacto = Physics.Raycast(origenRayo, direccionNormalizada, out raycaster, distanciaMaxima);
        Vector3 finalRayo = impacto
            ? raycaster.point
            : origenRayo + direccionNormalizada * distanciaMaxima;
        Debug.DrawLine(origenRayo, finalRayo, Color.red);

        if (!impacto)
        {
            return false;
        }

        Transform transformImpactado = raycaster.collider.transform;
        return transformImpactado == player || transformImpactado.IsChildOf(player);
    }

    public void recibirDaño(int daño)
    {
        if (muerto)
        {
            return;
        }

        vida -= daño;
        Debug.Log("vida enemigo: " + vida);
        if (vida <= 0)
        {
            muerto = true;
            CrearMonedaSiCorresponde();
            agent.enabled = false;
            collider.enabled = false;
            Destroy(gameObject, 5f);
            Animator.SetTrigger("muerto");
            FindAnyObjectByType<GameManager>().RestarEnemigo();
            return;
        }
        if (vida <= vidaMaxima /3)
        {
            Animator.SetTrigger("herido");
            Debug.Log ("esta herido");
        }
        else if (vida <= vidaMaxima / 2)
        {
            Animator.SetTrigger("mitadvida");
            Debug.Log("esta a mitad de vida");
        }
    }

    private void CrearMonedaSiCorresponde()
    {
        if (prefabMoneda == null || Random.value > probabilidadMoneda)
        {
            return;
        }

        for (int i = 0; i < cantidadMonedas; i++)
        {
            Vector2 desplazamiento = Random.insideUnitCircle * separacionMonedas;
            Vector3 posicionMoneda = transform.position
                + Vector3.up * alturaSpawnMoneda
                + new Vector3(desplazamiento.x, 0f, desplazamiento.y);

            Instantiate(prefabMoneda, posicionMoneda, Quaternion.identity);
        }
    }

    enum Estadoenemigo
    {
        patrullando,
        salvaje,
        venipaacapibe
    }
}
