using UnityEngine;

public class SeguirCamera : MonoBehaviour
{
    public Transform jogador;
    public Vector3 distancia;

    private void LateUpdate()
    {
        if (jogador != null)
            transform.position = jogador.position + distancia;
    }
}
