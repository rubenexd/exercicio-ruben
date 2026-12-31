using TMPro;
using UnityEngine;
//using UnityEngine.Ui;

public class ContarDistancia : MonoBehaviour
{
    public Transform jogador;
    public TMP_Text contar;

     void Update()
    {
      contar.text = jogador.position.z.ToString("0");  
    }
}
