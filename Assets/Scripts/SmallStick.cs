using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmallStick : MonoBehaviour
{
    Rigidbody2D rb;
    public float speed;
    public bool moveLimit;
    public GameObject Manager;
    
    void Start()
    {
        Manager = GameObject.FindGameObjectWithTag("Manager");
        rb = GetComponent<Rigidbody2D>();
    }

   
    void Update()
    {
        if (moveLimit==false)
        {
            rb.MovePosition(rb.position + Vector2.up * speed * Time.deltaTime);
        }
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "BigCircle")
        {
            transform.SetParent(other.transform);
            moveLimit = true;

            ScoreManager.Instance.AddScore(1);

            FindObjectOfType<BigCircleManager>().MaybeChangeDirection(0.5f);
        }
        if (other.gameObject.tag=="SmallCircle")
        {
            Manager.GetComponent<EndGame>().FinishGame();
        }
    }






}
