using UnityEngine;

/// <summary>
/// Cualquier objeto que quiera reaccionar a la mirada implementa esta interfaz.
/// GazePointer la busca en el objeto que tiene delante y le avisa.
/// </summary>
public interface IGazeTarget
{
    void OnGazeEnter(Transform viewer);
    void OnGazeStay(Transform viewer);
    void OnGazeExit(Transform viewer);
}