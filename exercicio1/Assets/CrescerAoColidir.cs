using UnityEngine;

public class CrescerAoColidir : MonoBehaviour
{
   private void OnCollisionEnter(Collision jogador)
    {
    
        if (jogador.gameObject.tag == "bad" )
    
    {

    transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);
    }
    }
 }


