using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Objeto que se recoge al mirarlo estando cerca.
/// Al recogerlo se oculta y queda guardado en Collectible.Collected.
/// El recuperador (Recaller) puede hacer que vuelva volando hacia el jugador.
/// </summary>
public class Collectible : MonoBehaviour, IGazeTarget
{
    /// <summary>Objetos recogidos hasta ahora.</summary>
    public static readonly List<Collectible> Collected = new List<Collectible>();

    [SerializeField, Tooltip("Distancia máxima (m) para poder recogerlo con la mirada")]
    private float collectDistance = 2.5f;
    [SerializeField, Tooltip("Escala extra mientras se mira, como aviso visual")]
    private float highlightScale = 1.25f;
    [SerializeField, Tooltip("Velocidad (m/s) al volar hacia el jugador")]
    private float flySpeed = 6f;
    [SerializeField, Tooltip("Altura (m) sobre el jugador a la que vuela")]
    private float flyHeight = 1.2f;

    private Vector3 baseScale;
    private Transform flyTarget; // distinto de null mientras vuela hacia el jugador

    private void Awake() => baseScale = transform.localScale;

    // La lista es estática: se vacía al cargar la escena para no arrastrar objetos destruidos.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Collected.Clear();

    // ---------- Mirada ----------

    public void OnGazeEnter(Transform viewer)
    {
        if (flyTarget == null) transform.localScale = baseScale * highlightScale;
    }

    public void OnGazeExit(Transform viewer) => transform.localScale = baseScale;

    public void OnGazeStay(Transform viewer)
    {
        if (flyTarget != null) return; // mientras vuela no se puede recoger
        // Se recoge solo si el jugador ha llegado hasta él
        if (Vector3.Distance(viewer.position, transform.position) <= collectDistance)
            Collect();
    }

    private void Collect()
    {
        transform.localScale = baseScale;
        if (!Collected.Contains(this)) Collected.Add(this);
        gameObject.SetActive(false);
    }

    // ---------- Recuperación ----------

    /// <summary>Reaparece donde se recogió y vuela hacia el jugador.</summary>
    public void FlyTo(Transform target)
    {
        flyTarget = target;
        transform.localScale = baseScale;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (flyTarget == null) return;

        Vector3 dest = flyTarget.position + Vector3.up * flyHeight;
        transform.position = Vector3.MoveTowards(transform.position, dest, flySpeed * Time.deltaTime);

        // Al llegar al jugador, vuelve a quedar recogido
        if (Vector3.Distance(transform.position, dest) < 0.3f)
        {
            flyTarget = null;
            gameObject.SetActive(false);
        }
    }
}