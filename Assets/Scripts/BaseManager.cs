using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class BaseManager : MonoBehaviour
{
    public Transform nextBasePosition;
       [SerializeField] BaseGeneration baseGeneration;
    public bool IsPooled;

    private void OnEnable()
    {
        baseGeneration.gameObject.SetActive(true);
    }

    public void Update()
    {
        
    }
}
