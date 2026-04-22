using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemRotator : MonoBehaviour
{
    [SerializeField] protected Vector3 startPosition;
    [SerializeField] protected float ItemAmplitude= 0.4f;
    [SerializeField] protected float ItemSpeed= 3f;
    private void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(new Vector3(0,50,0)*Time.deltaTime, Space.World);
        float newY = startPosition.y + Mathf.Sin(ItemSpeed*Time.time)* ItemAmplitude;
        transform.position = new Vector3 (startPosition.x,newY,startPosition.z);
    }
}
