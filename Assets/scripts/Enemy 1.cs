using UnityEngine;

public class Enemy1 : MonoBehaviour
{
    public GameObject Player;
    public GameObject Enemy;
    bool hitRight;
    bool hitLeft;
    bool hitUp;
    bool hitDown;
    LayerMask WallsLayerMask;
    public float speed = 1.98f;
    private Transform target;
    Animator anim;
    SpriteRenderer sr;
    Rigidbody2D rb;
    float yAxisMovementCurrent;
    float yAxisMovementPast;
    float xAxisMovementCurrent;
    float xAxisMovementPast;
    float roundedXaxisCurrent;
    float roundedYaxisCurrent;
    float roundedXaxisPast;
    float roundedYaxisPast;
    public Vector3 lastPosition; //x, y, z
    public Vector3 currentPosition; //x, y, z
    public Transform myTransform; //player x, y, z
    bool attack = false;
    float yPriority;
    float xPriority;
    float xDifference;
    float yDifference;

    void Start()
    {
        WallsLayerMask = LayerMask.GetMask("Walls");
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        myTransform = transform;
    }

    // Update is called once per frame
    void Update()
    {
        HasHitWall();
        FollowPlayer();
        CurrentPos();
        Rounding();
        //AnimRunning();
        //AnimAttacking();
        //Priority();
        NewAnims();
    }
    void NewAnims()
    {
        float dx, dy, originalDx, originalDy;



        dx = transform.position.x - target.transform.position.x;
        dy = transform.position.y - target.transform.position.y;

        originalDx = dx;
        originalDy = dy;


        if (dx < 0) dx = -dx;
        if (dy < 0) dy = -dy;

        if (dx > dy)
        {
            //move left/right
            if (originalDx > 0)
            {
                anim.SetBool("EnRunLeft", true);
                anim.SetBool("EnRunRight", false);
                anim.SetBool("EnRunUp", false);
                anim.SetBool("EnRunDown", false);

            }
            else
            {
                anim.SetBool("EnRunRight", true);
                anim.SetBool("EnRunLeft", false);
                anim.SetBool("EnRunUp", false);
                anim.SetBool("EnRunDown", false);
            }
        }
        else
        {
            //up/down animations
            if (originalDy > 0)
            {
                anim.SetBool("EnRunLeft", false);
                anim.SetBool("EnRunRight", false);
                anim.SetBool("EnRunUp", false);
                anim.SetBool("EnRunDown", true);
            }
            else
            {
                
                anim.SetBool("EnRunRight", false);
                anim.SetBool("EnRunLeft", false);
                anim.SetBool("EnRunUp", true);
                anim.SetBool("EnRunDown", false);
            }
        }
    }
    private void FixedUpdate()
    {
        lastPosition = myTransform.position; //lastPosition copies xyz every few (roughly 10) frames
        yAxisMovementPast = myTransform.position.y;
        xAxisMovementPast = myTransform.position.x;
    }
    void Priority()
    {
        //measures the distance the enemy is moving
        xDifference = roundedXaxisCurrent - roundedXaxisPast;
        yDifference = roundedYaxisCurrent - roundedYaxisPast;

        if (xDifference > 0 && yDifference > 0)             // if both numbs a positive
        {
            if (xDifference > yDifference)
            {
                xPriority = 1;
                yPriority = 0;
            }

        
            if (xDifference < yDifference)
            {
                xPriority = 0;
                yPriority = 1;
            }

        } 
        if (xDifference < 0 && yDifference > 0)             // if x is negative
        {
            if (((xDifference * -2) / 2) > yDifference)     //((xDifference * -2) / 2) turns negative numb to positive. 
            {                                               
                xPriority = 1;                              
                yPriority = 0;                             
            }                                               
                                                            
                                                           
            if (((xDifference * -2) / 2) < yDifference)     
            {
                xPriority = 0;
                yPriority = 1;
            }
        }
        if (xDifference > 0 && yDifference < 0)             // if y is negative
        {
            if (xDifference > ((yDifference * -2) / 2))     //((yDifference * -2) / 2) turns negative numb to positive.
            {
                xPriority = 1;
                yPriority = 0;
            }


            if (xDifference < ((yDifference * -2) / 2))
            {
                xPriority = 0;
                yPriority = 1;
            }

        }
        if (xDifference < 0 && yDifference < 0)             //if both numbs are negative
        {
            if (((xDifference * -2) / 2) > ((yDifference * -2) / 2))
            {
                xPriority = 1;
                yPriority = 0;
            }


            if (((xDifference * -2) / 2) > ((yDifference * -2) / 2))
            {
                xPriority = 0;
                yPriority = 1;
            }

        }
    }
    void AnimRunning()
    {
        if (roundedXaxisCurrent < roundedXaxisPast && attack == false && xPriority == 1)
        {
            anim.SetBool("EnRunLeft", true);
            anim.SetBool("EnRunRight", false);
            anim.SetBool("EnRunUp", false);
            anim.SetBool("EnRunDown", false);
        }
        if (roundedXaxisCurrent > roundedXaxisPast && attack == false && xPriority == 1)
        {
            anim.SetBool("EnRunRight", true);
            anim.SetBool("EnRunLeft", false);
            anim.SetBool("EnRunUp", false);
            anim.SetBool("EnRunDown", false);
        }
        if (roundedYaxisCurrent < roundedYaxisPast && attack == false && yPriority == 1)
        {
            anim.SetBool("EnRunLeft", false);
            anim.SetBool("EnRunRight", false);
            anim.SetBool("EnRunUp", false);
            anim.SetBool("EnRunDown", true);
        }
        if (roundedXaxisCurrent > roundedXaxisPast && attack == false && yPriority == 1)
        {
            anim.SetBool("EnRunRight", false);
            anim.SetBool("EnRunLeft", false);
            anim.SetBool("EnRunUp", true);
            anim.SetBool("EnRunDown", false);
        }
    }
    void AnimAttacking()
    {
        if (roundedXaxisCurrent < roundedXaxisPast && attack == true && xPriority == 1)
        {
            anim.SetBool("EnAttLeft", true);
            anim.SetBool("EnAttRight", false);
            anim.SetBool("EnAttUp", false);
            anim.SetBool("EnAttDown", false);
            anim.SetBool("EnRunLeft", false);
            anim.SetBool("EnRunRight", false);
            anim.SetBool("EnRunUp", false);
            anim.SetBool("EnRunDown", false);
        }
        if (roundedXaxisCurrent > roundedXaxisPast && attack == true && xPriority == 1)
        {
            anim.SetBool("EnAttLeft", false);
            anim.SetBool("EnAttRight", true);
            anim.SetBool("EnAttUp", false);
            anim.SetBool("EnAttDown", false);
            anim.SetBool("EnRunLeft", false);
            anim.SetBool("EnRunRight", false);
            anim.SetBool("EnRunUp", false);
            anim.SetBool("EnRunDown", false);
        }
        if (roundedYaxisCurrent < roundedYaxisPast && attack == true && yPriority == 1)
        {
            anim.SetBool("EnAttLeft", false);
            anim.SetBool("EnAttRight", false);
            anim.SetBool("EnAttUp", false);
            anim.SetBool("EnAttDown", true);
            anim.SetBool("EnRunLeft", false);
            anim.SetBool("EnRunRight", false);
            anim.SetBool("EnRunUp", false);
            anim.SetBool("EnRunDown", false);
        }
        if (roundedYaxisCurrent > roundedYaxisPast && attack == true && yPriority == 1)
        {
            anim.SetBool("EnAttLeft", false);
            anim.SetBool("EnAttRight", false);
            anim.SetBool("EnAttUp", true);
            anim.SetBool("EnAttDown", false);
            anim.SetBool("EnRunRight", false);
            anim.SetBool("EnRunLeft", false);
            anim.SetBool("EnRunUp", false);
            anim.SetBool("EnRunDown", false);
            anim.SetBool("EnRunDown", false);
        }
    }
    void Rounding()
    {
        //rounds all to 2 decimal points
        roundedXaxisCurrent = (Mathf.Round(xAxisMovementCurrent * 100)) / 100;
        roundedXaxisPast = (Mathf.Round(xAxisMovementPast * 100)) / 100;
        roundedYaxisPast = (Mathf.Round(yAxisMovementPast * 100)) / 100;
        roundedYaxisCurrent = (Mathf.Round(yAxisMovementCurrent * 100)) / 100;
    }
    void CurrentPos()
    {
        yAxisMovementCurrent = myTransform.position.y;
        xAxisMovementCurrent = myTransform.position.x;
        currentPosition = myTransform.position;
    }
    void HasHitWall()
    {
        bool hitRight = RayCheckRight(0.4f, 0.5f);
        bool hitLeft = RayCheckLeft(-0.4f, 0.5f);
        bool hitUp = RayCheckUp(0, 0.8f);
        bool hitDown = RayCheckDown(0, 0);
    }
    void FollowPlayer()
    {
        rb.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        
    }
    public bool RayCheckRight(float xoffs, float yoffs)
    {
        float rayLength = 0.2f; // length of raycast
        bool hitThingRight = false;

        // convert x and y offset into a Vector3 
        Vector3 offset = new Vector3(xoffs, yoffs, 0);

        //cast a ray downward starting at the sprite's position
        RaycastHit2D hitCheckRight;

        hitCheckRight = Physics2D.Raycast(transform.position + offset, Vector2.right, rayLength, WallsLayerMask);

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
        float rayLength = 0.2f; 
        bool hitThingLeft = false;

         
        Vector3 offset = new Vector3(xoffs, yoffs, 0);

        
        RaycastHit2D hitCheckLeft;

        hitCheckLeft = Physics2D.Raycast(transform.position + offset, Vector2.left, rayLength, WallsLayerMask);

        Color hitColor = Color.red;


        if (hitCheckLeft.collider == true)
        {
            hitColor = Color.green;
            hitThingLeft = true;
        }
        
        Debug.DrawRay(transform.position + offset, Vector2.left * rayLength, hitColor);
        return hitThingLeft;
    }
    public bool RayCheckUp(float xoffs, float yoffs)
    {
        float rayLength = 0.2f; 
        bool hitThingUp = false;

         
        Vector3 offset = new Vector3(xoffs, yoffs, 0);

        
        RaycastHit2D hitCheckUp;

        hitCheckUp = Physics2D.Raycast(transform.position + offset, Vector2.up, rayLength, WallsLayerMask);

        Color hitColor = Color.red;


        if (hitCheckUp.collider == true)
        {
            hitColor = Color.green;
            hitThingUp = true;
        }
        
        Debug.DrawRay(transform.position + offset, Vector2.up * rayLength, hitColor);
        return hitThingUp;
    }
    public bool RayCheckDown(float xoffs, float yoffs)
    {
        float rayLength = 0.2f;
        bool hitThingDown = false;

        
        Vector3 offset = new Vector3(xoffs, yoffs, 0);

        
        RaycastHit2D hitCheckDown;

        hitCheckDown = Physics2D.Raycast(transform.position + offset, Vector2.down, rayLength, WallsLayerMask);

        Color hitColor = Color.red;


        if (hitCheckDown.collider == true)
        {
            hitColor = Color.green;
            hitThingDown = true;
        }
        
        Debug.DrawRay(transform.position + offset, Vector2.down * rayLength, hitColor);
        return hitThingDown;
    }

}
