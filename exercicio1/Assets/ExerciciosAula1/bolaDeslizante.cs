using UnityEngine;

/// <summary>
/// Exercício de física: aplica continuamente uma força à bola através do
/// Rigidbody, sem alterar diretamente o Transform.
/// </summary>
public class bolaDeslizante : MonoBehaviour
{
    public Rigidbody bola;
    public Vector3 direcao = Vector3.forward;
    public float forca = 3f;

    private void Awake()
    {
        if (bola == null)
            bola = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (bola == null)
            return;

        bola.AddForce(direcao.normalized * forca, ForceMode.Force);
    }
}
