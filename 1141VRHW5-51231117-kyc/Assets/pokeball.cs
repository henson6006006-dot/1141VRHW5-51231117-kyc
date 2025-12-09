using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pokeball : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Shoot(Vector3 dir)
    {
        GetComponent<Rigidbody>().AddForce(dir);
    }

    // Update is called once per frame
    void OnCollisionEnter(Collision other)
    {
        GetComponent<Rigidbody>().iskinematic = true;
    }
    void Start()
    {
        Application.targetFrameRate = 60;
        Shoot(new Vector3(0, 200, 2000));
    }
}
