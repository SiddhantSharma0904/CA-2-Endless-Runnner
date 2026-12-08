using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;

public class Car_NPC : MonoBehaviour
{
    public float speed;
    private PlayerHealth health;

    public void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.forward);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            health.current_health -= 1;
            this.gameObject.SetActive(false);
            GameManager.instance.explosionVFX.Play();
        }
    }
}
