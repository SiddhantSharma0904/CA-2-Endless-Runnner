using Unity.Hierarchy;
using UnityEngine;

public class Car_NPC : MonoBehaviour
{
    public float speed;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
            gameObject.SetActive(false);

    }

    public void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }


}
