using UnityEngine;

/// <summary>
/// Encaminha os eventos de física do jogador para o GameManager da cena.
/// </summary>
public class PlayerRelay : MonoBehaviour
{
    public jogador gestor;

    private void OnCollisionEnter(Collision colisao)
    {
        if (gestor != null)
            gestor.TratarColisao(colisao);
    }

    private void OnTriggerEnter(Collider objeto)
    {
        if (gestor != null)
            gestor.TratarTrigger(objeto);
    }
}
