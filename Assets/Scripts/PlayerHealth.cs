
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int current_health = 1;
    public int max_health = 1;

    public GameObject GameOver;


    private void Start()
    {
        current_health = max_health;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
            current_health--;

        if (current_health <= 0)
        {
            gameObject.SetActive(false);

            GameOver.SetActive(true);
        }
    }
}


