using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class RepeatBackground : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector3 startPos;
    float repeatWidth;
    void Start()
    {
        startPos = transform.position;
        repeatWidth = GetComponent<BoxCollider>().size.z / 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.z > startPos.z + repeatWidth)
        {
            transform.position = startPos;
        }
    }
}

