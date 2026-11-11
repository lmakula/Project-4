using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollideTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered the mouse hole: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Mouse entered the hole!");

            SceneManager.LoadScene("Backyard");
        }
    }
}
