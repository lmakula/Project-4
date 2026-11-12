using UnityEngine;

public class CakeCollision : MonoBehaviour
{
    public GameObject winText;

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
           
            winText.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}