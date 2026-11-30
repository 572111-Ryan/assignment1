using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class Player : MonoBehaviour
{
    public SOPlayerSpeed myScriptableObject;
    //public GameObject BreakThisWall;
    public Vector3 lastPosition; //x, y, z
    public Vector3 currentPosition; //x, y, z
    public Transform myTransform; //player x, y, z
    public GameObject player;
    Rigidbody2D rb;
    InputAction moveAction;
    bool chargeEnable;
    Vector2 moveVel;
    int cooldown = 0;
    bool yLock;
    bool xLock;
    public GameObject Destructible;
    int charge;
    float yAxisMovementCurrent;
    float yAxisMovementPast;
    bool isMovingY;
    float xAxisMovementCurrent;
    float xAxisMovementPast;
    bool isMovingX;
    bool speeding = false;
    bool allowX;
    bool allowY;
    Animator anim;
    SpriteRenderer sr;
    float roundedXaxisCurrent;
    float roundedYaxisCurrent;
    float roundedXaxisPast;
    float roundedYaxisPast;
    bool hitRight;
    bool hitLeft;
    bool hitUp;
    bool hitDown;
    LayerMask EnemyLayerMask;
    bool shieldless;
    bool hitEnemy;
    public Transform TPhere;
    int destroySelf;

    //random bug - when the enemy is colliding with me on any direction my y axis is blocked and i can only move left or right until the collision stops

    void Start()
    {
        myTransform = transform; ///grabs player xyz
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        EnemyLayerMask = LayerMask.GetMask("Enemy");

    }

    void Update()
    {
        
        Vecs();
        Moving();
        Charging();
        Cooling();
        DirectionX();
        DirectionY();
        IsSpeeding();
        DirectionXspeeding();
        DirectionYspeeding();
        DirectionChecker();
        Rounding();
        HasHitEnemy();
        HitEnemyDirectional();
        CurrentPos();
        if (destroySelf == 1)
        {
            Destroy(player);
        }
    }
    
    
    void CurrentPos()
    {
        yAxisMovementCurrent = myTransform.position.y;
        xAxisMovementCurrent = myTransform.position.x;
        currentPosition = myTransform.position; //currentPosition copies xyz every frame
    }
    void HitEnemyDirectional()
    {
        if(hitDown == true && speeding == true)
        {
            hitEnemy = true;
            print("Convert Down raycheck answer works");                                      // this doesnt work
        }
        if (hitLeft == true && speeding == true)
        {
            hitEnemy = true;
            print("Convert Left raycheck answer works");                                      // this doesnt work
        }
        if (hitRight == true && speeding == true)
        {
            hitEnemy = true;
            print("Convert Right raycheck answer works");                                      // this doesnt work
        }
        if (hitUp == true && speeding == true)
        {
            hitEnemy = true;
            print("Convert Up raycheck answer works");                                         // this doesnt work
        }
    }
    private void FixedUpdate()
    {
        LastPos();
    }
    void LastPos()
    {
        lastPosition = myTransform.position; //lastPosition copies xyz every few (roughly 10) frames
        yAxisMovementPast = myTransform.position.y;
        xAxisMovementPast = myTransform.position.x;
    }
    void HasHitEnemy()              //this works fine
    {
        bool hitRight = RayCheckRight(0.4f, 0.5f);
        bool hitLeft = RayCheckLeft(-0.4f, 0.5f);
        bool hitUp = RayCheckUp(0, 0.8f);
        bool hitDown = RayCheckDown(0, 0);

    }


    void Rounding()
    {
        //rounds all to 2 decimal points
        roundedXaxisCurrent = (Mathf.Round(xAxisMovementCurrent * 100)) / 100;
        roundedXaxisPast = (Mathf.Round(xAxisMovementPast * 100)) / 100;
        roundedYaxisPast = (Mathf.Round(yAxisMovementPast * 100)) / 100;
        roundedYaxisCurrent = (Mathf.Round(yAxisMovementCurrent * 100)) / 100;
    }
    void IsSpeeding()
    {
        if (speeding == false && hitEnemy == false)
        {
            if (allowX == true)
            {
                myScriptableObject.xSpeed = 2;
            }
            if (allowY == true)
            {
                myScriptableObject.ySpeed = 2;
            }

        }
        if (speeding == true && hitEnemy == false)
        {
            if (allowX == true)
            {
                myScriptableObject.xSpeed = 4;
            }
            if (allowY == true)
            {
                myScriptableObject.ySpeed = 4;
            }

        }
    }
    void DirectionYspeeding()
    {
        if (yAxisMovementCurrent != yAxisMovementPast && myScriptableObject.ySpeed == 4)
        {
            myScriptableObject.xSpeed = 0;
            allowX = false;
        }
        else
        {
            allowX = true;
        }
    }

    void DirectionY()
    {
        if (yAxisMovementCurrent != yAxisMovementPast && myScriptableObject.ySpeed == 2)
        {
            myScriptableObject.xSpeed = 0;
            allowX = false;
        }
        else
        {
            allowX = true;
        }

    }
    void DirectionX()
    {
        if (xAxisMovementCurrent != xAxisMovementPast && myScriptableObject.xSpeed == 2)
        {
            myScriptableObject.ySpeed = 0;
            allowY = false;
            
        }
        else
        {
            allowY = true;
        }
    }
    void DirectionXspeeding()
    {
        if (xAxisMovementCurrent != xAxisMovementPast && myScriptableObject.xSpeed == 4)
        {
            myScriptableObject.ySpeed = 0;
            allowY = false;
        }
        else
        {
            allowY = true;
        }
    }
    void DirectionChecker()
    {
        if (roundedXaxisCurrent > roundedXaxisPast)
        {
            if (speeding == false)
            {
                anim.SetBool("MovRight", true);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);
                anim.SetBool("MovRightCharge", false);
                anim.SetBool("MoveLeftCharge", false);
                anim.SetBool("MovUpCharge", false);
                anim.SetBool("MovDownCharge", false);
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
            }
            if (speeding == true)
            {
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);
                anim.SetBool("MovRightCharge", true);
                anim.SetBool("MoveLeftCharge", false);
                anim.SetBool("MovUpCharge", false);
                anim.SetBool("MovDownCharge", false);
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
            }
            if (shieldless == true)
            {
                anim.SetBool("RightNS", true);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);
            }
        }
        if (roundedXaxisCurrent < roundedXaxisPast)
        {
            if (speeding == false)
            {
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", true);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);
                anim.SetBool("MovRightCharge", false);
                anim.SetBool("MoveLeftCharge", false);
                anim.SetBool("MovUpCharge", false);
                anim.SetBool("MovDownCharge", false);
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
            }
            if (speeding == true)
            {
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);
                anim.SetBool("MovRightCharge", false);
                anim.SetBool("MoveLeftCharge", true);
                anim.SetBool("MovUpCharge", false);
                anim.SetBool("MovDownCharge", false);
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
            }
            if (shieldless == true)
            {
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", true);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);
            }
        }
        if (roundedYaxisCurrent > roundedYaxisPast)
        {
            if (speeding == false)
            {
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", true);
                anim.SetBool("MovDown", false);
                anim.SetBool("MovRightCharge", false);
                anim.SetBool("MoveLeftCharge", false);
                anim.SetBool("MovUpCharge", false);
                anim.SetBool("MovDownCharge", false);
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
            }
            if (speeding == true)
            {
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);
                anim.SetBool("MovRightCharge", false);
                anim.SetBool("MoveLeftCharge", false);
                anim.SetBool("MovUpCharge", true);
                anim.SetBool("MovDownCharge", false);
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
            }
            if (shieldless == true)
            {
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", true);
                anim.SetBool("DownNS", false);
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);
            }
        }
        if (roundedYaxisCurrent < roundedYaxisPast)
        {
            if (speeding == false)
            {
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", true);
                anim.SetBool("MovRightCharge", false);
                anim.SetBool("MoveLeftCharge", false);
                anim.SetBool("MovUpCharge", false);
                anim.SetBool("MovDownCharge", false);
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
            }
            if (speeding == true)
            {
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);
                anim.SetBool("MovRightCharge", false);
                anim.SetBool("MoveLeftCharge", false);
                anim.SetBool("MovUpCharge", false);
                anim.SetBool("MovDownCharge", true);
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", false);
            }
            if (shieldless == true)
            {
                anim.SetBool("RightNS", false);
                anim.SetBool("LeftNS", false);
                anim.SetBool("UpNS", false);
                anim.SetBool("DownNS", true);
                anim.SetBool("MovRight", false);
                anim.SetBool("MovLeft", false);
                anim.SetBool("MovUp", false);
                anim.SetBool("MovDown", false);

            }
        }
    }

    /*void DirectionY()
    {
        if (yAxisMovementCurrent != yAxisMovementPast && myScriptableObject.ySpeed == 10)
        {
            myScriptableObject.xSpeed = 0;
        }
        else
        {
            if (speeding == true)
            {
                myScriptableObject.xSpeed = 10;
            }
            if (speeding == false)
            {
                myScriptableObject.xSpeed = 5;
            }
        }
    }
     void DirectionX()
    {
        if (xAxisMovementCurrent != xAxisMovementPast && myScriptableObject.xSpeed == 10)
        {
            myScriptableObject.ySpeed = 0;
        }
        else
        {
            if (speeding == true)
            {
                myScriptableObject.ySpeed = 10;
            }
            if (speeding == false)
            {
                myScriptableObject.ySpeed = 5;
            }
        }
    }*/

    void Vecs()
    {
        Vector2 moveVel = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = new Vector2(moveVel.x * (myScriptableObject.xSpeed), moveVel.y * (myScriptableObject.ySpeed));

    }
    void Moving()
    {
        if(currentPosition != lastPosition)
        {
            chargeEnable = true;
        }
        else
        {
            chargeEnable = false;
            
        }
    }
    public IEnumerator waitTwoSeconds()
    {
        // 2 second delay so charge cant be spammed
        charge = 2;
        yield return new WaitForSecondsRealtime(8); 
        charge = 0;
        shieldless = false;
    }
    public IEnumerator hitEnemyOrEndLag()
    {
        yield return new WaitForSecondsRealtime(2); // waits for charge to end
        if ( hitEnemy == true )                     // checks if player hit enemy during charge
        {
            print("Waited 2 seconds");              // This doesnt work
            hitEnemy = false;
        }
        else                                        // if enemy isnt hit this give the player "end lag" (stops them from moving for 3 seconds)
        {                                           
            myScriptableObject.xSpeed = 0;
            myScriptableObject.ySpeed = 0;
            yield return new WaitForSecondsRealtime(3); //this is the endlag time of 3 seconds to allow the enemy to catch up and punish the player
            print("waited three seconds");              //this works
            myScriptableObject.xSpeed = 2;
            myScriptableObject.ySpeed = 2;
            hitEnemy = false;
        }
    }

    void Cooling()
    {
        if(charge == 1 && Keyboard.current.fKey.wasPressedThisFrame)
        {
            StartCoroutine(waitTwoSeconds());
            StartCoroutine(ChargeSpeed());
            StartCoroutine(hitEnemyOrEndLag());
        }
    }
    void Charging()
    {
        //when all conditions are met pressing "f" causes you to charge
        if (chargeEnable == true && charge == 0 && Keyboard.current.fKey.wasPressedThisFrame) 
        {
            charge = 1;
        }
    }
    public IEnumerator ChargeSpeed()
    {
        myScriptableObject.xSpeed = 4;
        myScriptableObject.ySpeed = 4;
        speeding = true;
        yield return new WaitForSecondsRealtime(2.5f);
        if (hitEnemy == true)                                       //this doesnt work
        {
            print("Hit enemy check works");                 
            myScriptableObject.xSpeed = 2;
            myScriptableObject.ySpeed = 2;
        }
        
        speeding = false;
        shieldless = true;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == ("ExitTag"))
        {
            player.gameObject.transform.position = TPhere.position;
        }
        if (collision.gameObject.tag == ("Enemy") && shieldless == false)
        {
            StartCoroutine(waitTwoSeconds());
        }
        if (collision.gameObject.tag == ("Enemy") && shieldless == true)
        {
            destroySelf = 1;
        }
    }
    
      
    


    public bool RayCheckRight(float xoffs, float yoffs)
    {
        float rayLength = 0.2f; // length of raycast
        bool hitThingRight = false;

        // convert x and y offset into a Vector3 
        Vector3 offset = new Vector3(xoffs, yoffs, 0);

        //cast a ray downward starting at the sprite's position
        RaycastHit2D hitCheckRight;

        hitCheckRight = Physics2D.Raycast(transform.position + offset, Vector2.right, rayLength, EnemyLayerMask);

        Color hitColor = Color.red;


        if (hitCheckRight.collider == true)
        {
            hitColor = Color.green;
            hitThingRight = true;
        }
        // draw a debug ray to show ray's position
        // You need to enable gizmos in the editor to see these
        Debug.DrawRay(transform.position + offset, Vector2.right * rayLength, hitColor);
        return hitThingRight;
    }
    public bool RayCheckLeft(float xoffs, float yoffs)
    {
        float rayLength = 0.2f; // length of raycast
        bool hitThingLeft = false;

        // convert x and y offset into a Vector3 
        Vector3 offset = new Vector3(xoffs, yoffs, 0);

        //cast a ray downward starting at the sprite's position
        RaycastHit2D hitCheckLeft;

        hitCheckLeft = Physics2D.Raycast(transform.position + offset, Vector2.left, rayLength, EnemyLayerMask);

        Color hitColor = Color.red;


        if (hitCheckLeft.collider == true)
        {
            hitColor = Color.green;
            hitThingLeft = true;
        }
        // draw a debug ray to show ray's position
        // You need to enable gizmos in the editor to see these
        Debug.DrawRay(transform.position + offset, Vector2.left * rayLength, hitColor);
        return hitThingLeft;
    }
    public bool RayCheckUp(float xoffs, float yoffs)
    {
        float rayLength = 0.2f; // length of raycast
        bool hitThingUp = false;

        // convert x and y offset into a Vector3 
        Vector3 offset = new Vector3(xoffs, yoffs, 0);

        //cast a ray downward starting at the sprite's position
        RaycastHit2D hitCheckUp;

        hitCheckUp = Physics2D.Raycast(transform.position + offset, Vector2.up, rayLength, EnemyLayerMask);

        Color hitColor = Color.red;


        if (hitCheckUp.collider == true)
        {
            hitColor = Color.green;
            hitThingUp = true;
        }
        // draw a debug ray to show ray's position
        // You need to enable gizmos in the editor to see these
        Debug.DrawRay(transform.position + offset, Vector2.up * rayLength, hitColor);
        return hitThingUp;
    }
    public bool RayCheckDown(float xoffs, float yoffs)
    {
        float rayLength = 0.2f; // length of raycast
        bool hitThingDown = false;

        // convert x and y offset into a Vector3 
        Vector3 offset = new Vector3(xoffs, yoffs, 0);

        //cast a ray downward starting at the sprite's position
        RaycastHit2D hitCheckDown;

        hitCheckDown = Physics2D.Raycast(transform.position + offset, Vector2.down, rayLength, EnemyLayerMask);

        Color hitColor = Color.red;


        if (hitCheckDown.collider == true)
        {
            hitColor = Color.green;
            hitThingDown = true;
        }
        // draw a debug ray to show ray's position
        // You need to enable gizmos in the editor to see these
        Debug.DrawRay(transform.position + offset, Vector2.down * rayLength, hitColor);
        return hitThingDown;
    }

}