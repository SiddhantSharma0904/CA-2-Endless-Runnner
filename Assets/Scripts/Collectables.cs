using UnityEngine;
using System;

public class Collectables : MonoBehaviour
{
    bool isMagnetised;
    Vector3 initPos;
    bool isMoved;
    [SerializeField] bool isPowerUp;
    private int coinvalue = 1;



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
            Collect();
            AudioManager.Instance.PlayCoinCollectSound();
            this.gameObject.SetActive(false);
            
            

        }
        else if(other.tag == "MagnetRange" && !isPowerUp)
        {
            initPos = this.transform.localPosition;
            isMoved = true;
            isMagnetised = true;
        }
    }

    private void Collect()
    {
        if (CoinCounter.Instance != null)
            CoinCounter.Instance.AddCoin(coinvalue);
    }
}
