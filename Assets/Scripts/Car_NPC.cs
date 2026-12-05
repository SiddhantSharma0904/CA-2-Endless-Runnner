using Unity.Hierarchy;
using UnityEngine;

public class Car_NPC : MonoBehaviour
{
    public float speed;
    public ParticleSystem explosion;

    public void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }


}
