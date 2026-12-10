using UnityEngine;

public class CheeseManager : MonoBehaviour
{
    private GameObject[] cheeses;

    void Start()
    {
        cheeses = GameObject.FindGameObjectsWithTag("PickUp");
    }

    public void RespawnCheeses()
    {
        foreach (GameObject cheese in cheeses)
        {
            cheese.SetActive(true);

              if (cheese != null)
                cheese.SetActive(true);
        }
    }



}
