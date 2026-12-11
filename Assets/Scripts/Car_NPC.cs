using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;

public class Car_NPC : MonoBehaviour
{
    public float speed;
    private PlayerHealth health;
    public AudioManager audio;

    public void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.forward);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            if(other.GetComponent<PlayerPowerUpController>().isShieldActive)
            {
                this.gameObject.SetActive(false);
                GameManager.instance.explosionVFX.Play();
                AudioManager.Instance.PlayCollisionSound();

                return;
            }

            health = other.GetComponent<PlayerHealth>();
            health.current_health -= 1;
            this.gameObject.SetActive(false);
            GameManager.instance.explosionVFX.Play();

            AudioManager.Instance.PlayCollisionSound();
        }

        
    }
}
