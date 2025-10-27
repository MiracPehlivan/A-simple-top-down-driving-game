using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Delivery : MonoBehaviour
{

    bool hasPizza;
    public float destroyTime = 0.3f;

    public Color32 hasPizzaColor = new Color32(1, 1, 1, 1);
    public Color32 noPizzaColor = new Color32(1, 1, 1, 1);

    SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("s ve kadim dostu j");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Pizza" && !hasPizza)
        {
            Debug.Log("Pizza Time");
            hasPizza = true;
            Destroy(other.gameObject , destroyTime);
            spriteRenderer.color = hasPizzaColor;
        }

        if (other.tag == "Customer" && hasPizza== true)
        {
            Debug.Log("Galaksinin En Ýyi Pizzasý");
            hasPizza= false;
            spriteRenderer.color = noPizzaColor;
        }

       
    }
}
