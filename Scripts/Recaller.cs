using UnityEngine;

/// <summary>
/// Objeto recuperador. Al mirarlo durante dwellTime segundos,
/// todos los objetos recogidos reaparecen y vuelan hacia el jugador.
/// Necesita un Collider para que GazePointer lo detecte.
/// </summary>
public class Recaller : MonoBehaviour, IGazeTarget
{
    [SerializeField, Tooltip("Segundos mirándolo para activarlo (evita activaciones sin querer)")]
    private float dwellTime = 1f;
    [SerializeField] private float highlightScale = 1.15f;

    private Vector3 baseScale;
    private float gazeTimer;
    private bool triggered;

    private void Awake() => baseScale = transform.localScale;

    public void OnGazeEnter(Transform viewer)
    {
        gazeTimer = 0f;
        triggered = false;
        transform.localScale = baseScale * highlightScale;
    }

    public void OnGazeStay(Transform viewer)
    {
        if (triggered) return;

        gazeTimer += Time.deltaTime;
        if (gazeTimer < dwellTime) return;

        triggered = true; // una vez por mirada: hay que apartar la vista para repetir
        foreach (Collectible c in Collectible.Collected)
            c.FlyTo(viewer);
    }

    public void OnGazeExit(Transform viewer) => transform.localScale = baseScale;
}