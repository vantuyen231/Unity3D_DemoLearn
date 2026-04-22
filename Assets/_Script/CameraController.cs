using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] protected Transform player;
    [SerializeField] protected Vector3 offset;
    [SerializeField] protected Vector3 currentVelocity = Vector3.zero;
    [SerializeField] protected float smoothTime = 0.3f;
    void Start()
    {
        player = GameObject.Find("Player").transform;
        offset = transform.position - player.transform.position;
    }

    void LateUpdate()
    {
        if(player != null)
        {
            Vector3 desiredPosition = offset + player.transform.position;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothTime);
        }
        return;
    }
}
