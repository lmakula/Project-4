using UnityEngine;

public class mouseTraps : MonoBehaviour
{
     private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            
            gameObject.SetActive(false);
        }
    }
}
