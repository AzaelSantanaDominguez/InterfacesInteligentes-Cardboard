using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Objeto que se recoge al mirarlo estando cerca.
/// Al recogerlo se oculta y queda guardado en Collectible.Collected,
/// que es la lista que usará el objeto recuperador.
/// </summary>
public class Collectible : MonoBehaviour, IGazeTarget
{
    /// <summary>Objetos recogidos hasta ahora.</summary>
    public static readonly List<Collectible> Collected = new List<Collectible>();

    [SerializeField, Tooltip("Distancia máxima (m) para poder recogerlo con la mirada")]
    private float collectDistance = 2.5f;
    [SerializeField, Tooltip("Escala extra mientras se mira, como aviso visual")]
    private float highlightScale = 1.25f;

    private Vector3 baseScale;

    private void Awake() => baseScale = transform.localScale;

    // La lista es estática: se vacía al cargar la escena para no arrastrar objetos destruidos.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Collected.Clear();

    public void OnGazeEnter(Transform viewer) => transform.localScale = baseScale * highlightScale;

    public void OnGazeExit(Transform viewer) => transform.localScale = baseScale;

    public void OnGazeStay(Transform viewer)
    {
        // Se recoge solo si el jugador ha llegado hasta él
        if (Vector3.Distance(viewer.position, transform.position) <= collectDistance)
            Collect();
    }

    private void Collect()
    {
        transform.localScale = baseScale;
        Collected.Add(this);
        gameObject.SetActive(false);
    }
}