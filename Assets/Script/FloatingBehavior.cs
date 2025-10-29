using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingBehavior : MonoBehaviour
{
    public float amplitude = 3.0f;
    public float frequency = 1.0f;

    void Update()
    {
        FloatingMovement();
    }

    void FloatingMovement()
    {
        float yValue = transform.position.y + Mathf.Sin(Time.time * frequency) * amplitude * Time.deltaTime;
        transform.position = new Vector3(transform.position.x, yValue, transform.position.z);
    }
}
