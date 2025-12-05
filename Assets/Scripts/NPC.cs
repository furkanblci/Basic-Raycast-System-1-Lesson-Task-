using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class NPC : MonoBehaviour
{
    public float speed=5f;

    

    
    private void Update()
    {
        
        transform.Translate(Vector3.forward*speed*Time.deltaTime);
    }
}
