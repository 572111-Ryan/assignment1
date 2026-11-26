using Unity.VisualScripting;
using UnityEngine;

public class Exit : MonoBehaviour
{
    public GameObject Player;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    /*private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject = Player)
        {
            (rb.transform.position. += rb.transform.forward * distance);
        }
    }*/
}
