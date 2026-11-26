/*using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class BreakPlease : MonoBehaviour
{
    public SOPlayerSpeed myScriptableObject;
    public GameObject player;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        PlayerCollision();
        Charge();
    }
    void Charge()
    {
        if (myScriptableObject.charge == 1 && Keyboard.current.fKey.wasPressedThisFrame)
        {
            StartCoroutine(myScriptableObject.waitTwoSeconds());
        }
    }
    void PlayerCollision()
    {
        void OnCollisionEnter2D(UnityEngine.Collision2D collision)
    
            if (myScriptableObject.charge == 2) 
            {
                {
                    if (collision.gameObject == player)
                    {
                        print("Player has collided");
                    }
                }
            }
        }
    }*/
