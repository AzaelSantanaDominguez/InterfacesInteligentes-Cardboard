using UnityEngine;

/// <summary>
/// Va en la cámara. Cada frame lanza un rayo hacia donde mira el jugador
/// y avisa al IGazeTarget que tenga delante: entra, sigue mirando o sale.
/// </summary>
public class GazePointer : MonoBehaviour
{
    [SerializeField] private float maxDistance = 50f;
    [SerializeField, Tooltip("Capas que puede detectar la mirada")]
    private LayerMask layers = ~0;
    [SerializeField, Tooltip("Objeto raíz del jugador, para medir distancias (Player)")]
    private Transform viewer;

    private IGazeTarget current;

    private void Awake()
    {
        if (viewer == null) viewer = transform.root;
    }

    private void Update()
    {
        IGazeTarget hitTarget = null;

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit,
                            maxDistance, layers, QueryTriggerInteraction.Collide))
        {
            // GetComponentInParent: funciona aunque el collider esté en un hijo del modelo
            hitTarget = hit.collider.GetComponentInParent<IGazeTarget>();
        }

        if (hitTarget != current)
        {
            current?.OnGazeExit(viewer);
            current = hitTarget;
            current?.OnGazeEnter(viewer);
        }

        current?.OnGazeStay(viewer);
    }

    private void OnDisable()
    {
        current?.OnGazeExit(viewer);
        current = null;
    }
}