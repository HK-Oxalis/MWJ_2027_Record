using System;
using UnityEngine;

public class CreatureEntity : MonoBehaviour
{
    [SerializeField] public CreatureData data { get; private set; }
    
    public bool isOnCamera { get; private set; }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnBecameVisible()
    {
        isOnCamera = true;
    }

    public void OnBecameInvisible()
    {
        isOnCamera = false;
    }
}
