using UnityEngine;
using System;

public class Collectables : MonoBehaviour
{
    bool isMagnetised;
    Vector3 initPos;
    bool isMoved;
    [SerializeField] bool isPowerUp;


    private void OnEnable()
    {
        if(isMoved)
        {
            isMoved = false;
            this.transform.localPosition = initPos;
            isMagnetised = false;
        }
    }

    private void Update()
    {
        if (isMagnetised)
        {
            Vector3 collectPos = GameManager.instance.playerMovement.transform.position;
            collectPos.y += 1f;

            this.transform.position = Vector3.MoveTowards(this.transform.position, collectPos, Time.deltaTime * 25f);

            if (this.transform.position == collectPos)
            {
                isMagnetised = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            GameManager.instance.CollectablesCount += (1 * GameManager.instance.coinMultiplier);
            this.gameObject.SetActive(false);
        }
        else if(other.tag == "MagnetRange" && !isPowerUp)
        {
            initPos = this.transform.localPosition;
            isMoved = true;
            isMagnetised = true;
        }
    }
}
