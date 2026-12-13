using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Va en Player (con CharacterController).
///  - Con la vista: mirando hacia abajo más de walkAngle grados, avanza hacia donde mira.
///  - Con mando: si hay un gamepad Bluetooth conectado, el stick izquierdo mueve al jugador.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class GazeWalk : MonoBehaviour
{
    [SerializeField] private Transform head; // la cámara
    [SerializeField] private float speed = 2f;
    [SerializeField, Tooltip("Grados por debajo del horizonte a partir de los que se camina")]
    private float walkAngle = 30f;
    [SerializeField, Tooltip("Por encima de este ángulo (mirando a los pies) no se camina")]
    private float maxAngle = 80f;

    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (head == null) head = GetComponentInChildren<Camera>().transform;
    }

    private void Update()
    {
        // Dirección horizontal de la mirada
        Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        Vector3 move = Vector3.zero;

        var pad = Gamepad.current;
        if (pad != null && pad.leftStick.ReadValue().sqrMagnitude > 0.01f)
        {
            Vector2 stick = pad.leftStick.ReadValue();
            move = forward * stick.y + right * stick.x;
        }
        else
        {
            // Ángulo de la cabeza: eulerAngles.x va de 0 a 360; positivo = mirando abajo
            float pitch = head.eulerAngles.x;
            if (pitch > 180f) pitch -= 360f;
            if (pitch > walkAngle && pitch < maxAngle) move = forward;
        }

        // SimpleMove aplica la gravedad solo, así el jugador sigue el relieve del terreno
        controller.SimpleMove(move * speed);
    }
}