using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Driver : MonoBehaviour
{
    public float rotateSpeed ;
    public float translateSpeed;
    public float slowSpeed;
    public float fastSpeed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Faster")
        {
            translateSpeed=fastSpeed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        translateSpeed=slowSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        float driverX = Input.GetAxis("Horizontal");
        float driverY = Input.GetAxis("Vertical");

        transform.Rotate(0, 0, -driverX * rotateSpeed * Time.deltaTime);
        transform.Translate(0, driverY * translateSpeed * Time.deltaTime, 0);

    }

        /* if (Input.GetKey("a"))
        {
            transform.Rotate(0, 0, 30 * Time.deltaTime * driverSpeed);
           
            
        }

        if (Input.GetKey("d"))
        {
            transform.Rotate(0, 0,-(30 * Time.deltaTime * driverSpeed));


        }

        if (Input.GetKey("w"))
        {
            
            transform.Translate(0, rotateSpeed * Time.deltaTime, 0);
            
        }*/
}
