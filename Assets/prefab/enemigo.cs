using System.Collections.Generic;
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
    [Tooltip("Nombre del GameObject con los waypoints compartidos. Los enemigos que spawnea el SpawnerOleadas los buscan solos por este nombre.")]
    [SerializeField] private string nombreGrupoWaypoints = "caminospawns";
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
    [Tooltip("Puntos que suma al marcador al eliminarlo (normal 100, rapida 50, tanque 300).")]
    [SerializeField] private int puntosAlMorir = 100;
    [SerializeField] private float alturaSpawnMoneda = 1f;
    [SerializeField] private float separacionMonedas = 0.25f;
    [Header("Patrulla automatica (sin waypoints)")]
    [Tooltip("Radio del circulo que patrulla cuando no tiene waypoints asignados en el Inspector.")]
    [SerializeField] private float radioPatrullaAutomatica = 4f;
    [Min(3)]
    [Tooltip("Cantidad de puntos del circulo de patrulla automatica.")]
    [SerializeField] private int puntosPatrullaAutomatica = 6;
    private readonly List<GameObject> waypointsAutomaticos = new List<GameObject>();
    private static Transform grupoWaypointsCompartido;
    private readonly HashSet<string> parametrosAnimator = new HashSet<string>();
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

        // Se cachea antes de tocar cualquier trigger: si el controller no tiene
        // "patrullando"/"bufado"/etc. Unity llenaba la consola de warnings.
        CachearParametrosAnimator();

        if (player == null && !BuscarJugador())
        {
            Debug.LogWarning("No se encontró al jugador (tag Player): el enemigo solo va a patrullar.", this);
        }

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

        ResolverWaypoints();

    }

    // Update is called once per frame
    void Update()
    {
        // El objeto sigue vivo 5s después de morir: cortamos acá para no tocar el
        // NavMeshAgent desactivado (Unity llenaba la consola de errores en cada frame).
        if (muerto)
        {
            return;
        }

        RaycastHit raycaster;

        if (estado != estadoAnterior)
        {
            ProcesarEntradaEstado();
            estadoAnterior = estado;
        }

        switch (estado)
        {
            case Estadoenemigo.patrullando:
                // Sin waypoints validos no se toca el agente: antes esto tiraba
                // UnassignedReferenceException en cada frame.
                if (waypoints == null || waypoints.Length == 0)
                {
                    break;
                }

                if (agent.enabled && agent.isOnNavMesh)
                {
                    Transform waypointActual = waypoints[currentWaypointIndex];

                    if (waypointActual != null)
                    {
                        agent.SetDestination(waypointActual.position);
                    }
                }
                if (!agent.pathPending && agent.remainingDistance < 0.5f)
                {
                    currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
                }
                if (JugadorVisible(distanciaray, out raycaster))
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
                        DispararTrigger("atacado");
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
                        DispararTrigger("atacado");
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
                DispararTrigger("patrullando");
                break;

            case Estadoenemigo.venipaacapibe:
                agent.speed = velocidad;
                DispararTrigger("persecucion");
                break;

            case Estadoenemigo.salvaje:
                agent.speed = velocidad + bufovelocidad;
                DispararTrigger("bufado");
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

    // Vuelve salvaje al enemigo. Lo llama ZonaSalvaje porque "estado" es privado.
    public void VolverSalvaje()
    {
        if (muerto || estado == Estadoenemigo.salvaje)
        {
            return;
        }

        if (player == null)
        {
            BuscarJugador();
        }

        tiemposinveraljugador = 0f;
        estado = Estadoenemigo.salvaje;
    }

    // Resuelve la referencia al jugador si quedó vacía en el Inspector.
    private bool BuscarJugador()
    {
        GameObject jugador = GameObject.FindWithTag("Player");

        if (jugador == null)
        {
            vidajugador vidaEncontrada = FindAnyObjectByType<vidajugador>();
            if (vidaEncontrada == null)
            {
                return false;
            }

            jugador = vidaEncontrada.gameObject;
        }

        player = jugador.transform;
        return true;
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
            DispararTrigger("muerto");
            GameManager gameManager = FindAnyObjectByType<GameManager>();
            if (gameManager != null)
            {
                gameManager.RestarEnemigo(puntosAlMorir);
            }
            return;
        }
        if (vida <= vidaMaxima /3)
        {
            DispararTrigger("herido");
            Debug.Log ("esta herido");
        }
        else if (vida <= vidaMaxima / 2)
        {
            DispararTrigger("mitadvida");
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

    // Resuelve los waypoints en este orden: 1) el array del Inspector, 2) el grupo
    // del Inspector, 3) el grupo compartido "caminospawns" (los clones del spawner
    // no pueden guardar referencias de escena), 4) patrulla automatica en circulo.
    private void ResolverWaypoints()
    {
        waypoints = LimpiarWaypointsInvalidos(waypoints);

        if (grupoWaypoints != null)
        {
            waypoints = WaypointsDelGrupo(grupoWaypoints);
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            Transform grupoCompartido = BuscarGrupoWaypointsCompartido();

            if (grupoCompartido != null)
            {
                grupoWaypoints = grupoCompartido;
                waypoints = WaypointsDelGrupo(grupoCompartido);

                if (waypoints.Length > 0)
                {
                    Debug.Log(name + ": usando '" + nombreGrupoWaypoints + "' con " + waypoints.Length + " waypoints.", this);
                }
            }
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            waypoints = GenerarWaypointsAlrededor();
        }

        currentWaypointIndex = 0;
    }

    // Saca referencias rotas (prefab copiado de la escena) y transformaciones nulas.
    private Transform[] LimpiarWaypointsInvalidos(Transform[] original)
    {
        if (original == null)
        {
            return null;
        }

        List<Transform> validos = new List<Transform>(original.Length);

        foreach (Transform candidato in original)
        {
            if (candidato != null)
            {
                validos.Add(candidato);
            }
        }

        return validos.ToArray();
    }

    // Hijos del grupo, salteando el propio grupo y cualquier hueso de este enemigo.
    private Transform[] WaypointsDelGrupo(Transform grupo)
    {
        List<Transform> validos = new List<Transform>();

        if (grupo == null)
        {
            return validos.ToArray();
        }

        foreach (Transform candidato in grupo.GetComponentsInChildren<Transform>(true))
        {
            if (candidato == null || candidato == grupo)
            {
                continue;
            }

            // Si el grupo asignado es este mismo enemigo, sus hijos son huesos: no sirven.
            if (candidato.IsChildOf(transform))
            {
                continue;
            }

            validos.Add(candidato);
        }

        return validos.ToArray();
    }

    // Los clones del spawner buscan el grupo por nombre. Se cachea en static para
    // no repetir el Find por cada enemigo.
    private Transform BuscarGrupoWaypointsCompartido()
    {
        if (grupoWaypointsCompartido != null)
        {
            return grupoWaypointsCompartido;
        }

        if (string.IsNullOrWhiteSpace(nombreGrupoWaypoints))
        {
            return null;
        }

        GameObject encontrado = GameObject.Find(nombreGrupoWaypoints);

        if (encontrado == null)
        {
            return null;
        }

        grupoWaypointsCompartido = encontrado.transform;
        return grupoWaypointsCompartido;
    }

    // Guarda solo los triggers que el controller tiene de verdad, para no llenar la
    // consola con "Parameter 'x' does not exist" / "Animator is not playing...".
    private void CachearParametrosAnimator()
    {
        parametrosAnimator.Clear();

        if (Animator == null || Animator.runtimeAnimatorController == null)
        {
            return;
        }

        foreach (AnimatorControllerParameter parametro in Animator.parameters)
        {
            if (parametro.type == AnimatorControllerParameterType.Trigger)
            {
                parametrosAnimator.Add(parametro.name);
            }
        }
    }

    private void DispararTrigger(string nombre)
    {
        if (Animator == null || string.IsNullOrEmpty(nombre) || !parametrosAnimator.Contains(nombre))
        {
            return;
        }

        Animator.SetTrigger(nombre);
    }
    // Si no hay waypoints en el Inspector, arma un circulo de puntos sobre el NavMesh
    // alrededor del lugar donde esta colocado: patrulla igual sin configurar nada.
    private Transform[] GenerarWaypointsAlrededor()
    {
        List<Transform> generados = new List<Transform>();
        int puntos = Mathf.Max(3, puntosPatrullaAutomatica);
        float paso = 360f / puntos;

        for (int i = 0; i < puntos; i++)
        {
            float angulo = paso * i * Mathf.Deg2Rad;
            Vector3 candidato = transform.position
                + new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * radioPatrullaAutomatica;

            if (!NavMesh.SamplePosition(candidato, out NavMeshHit impacto, radioPatrullaAutomatica, NavMesh.AllAreas))
            {
                continue;
            }

            GameObject waypointAuto = new GameObject(name + " (waypoint auto " + i + ")");
            waypointAuto.transform.SetPositionAndRotation(impacto.position, transform.rotation);
            waypointsAutomaticos.Add(waypointAuto);
            generados.Add(waypointAuto.transform);
        }

        if (generados.Count == 0)
        {
            // Sin NavMesh alrededor: patrulla en el lugar en vez de apagarse.
            generados.Add(transform);
        }

        Debug.Log(name + ": sin waypoints asignados, patrulla automatica de " + generados.Count + " puntos.", this);

        return generados.ToArray();
    }

    // Los waypoints creados en runtime no deben quedar colgados cuando el enemigo se destruye.
    private void OnDestroy()
    {
        foreach (GameObject waypointAuto in waypointsAutomaticos)
        {
            if (waypointAuto != null)
            {
                Destroy(waypointAuto);
            }
        }
    }

    enum Estadoenemigo
    {
        patrullando,
        salvaje,
        venipaacapibe
    }
}
