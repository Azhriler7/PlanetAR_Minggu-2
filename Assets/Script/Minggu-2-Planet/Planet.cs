using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Planet : MonoBehaviour
{
    public float kecepatanRotasi = 20f;

    // Update
    void Update()
    {
        transform.Rotate(0f, kecepatanRotasi * Time.deltaTime, 0f);
    }
}