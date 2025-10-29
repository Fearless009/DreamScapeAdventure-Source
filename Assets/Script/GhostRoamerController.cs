using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
using UnityEngine.EventSystems;

public class GhostRoamerController : MonoBehaviour
{
    /*
     * public:
     */
    public Transform spriteTransform;
    public float speed;
    public float patrolSpeed;
    public float nextWaypointDistance;
    public Transform[] patrolPoints;
    public float waitAtPatrolPoint;
    public float jumpForce;


    /*
     * private:
     */
    private float amplitude = 5.0f;
    private float frequency = 2.0f;

    private Path path;
    private int currentWaypoint = 0;
    private bool bReachedEndOfPath = false;
    private Seeker seeker;
    private Rigidbody2D theRB;
    private Transform target;
    private bool bDetectedPlayer = false;
    private int currentPatrolpoint;
    private float waitCounter;
    private Vector2 direction;
    private Vector2 force;


    private void Start()
    {
        patrolSpeed = 5f;
        jumpForce = 10f;
        nextWaypointDistance = 6f;
        seeker = GetComponent<Seeker>();
        theRB = GetComponent<Rigidbody2D>();
        target = PlayerHealthController.instance.transform;
        
        InvokeRepeating("UpdatePath", 0f, 0.5f);

        waitCounter = waitAtPatrolPoint;

        //Detatching Patrol points from parent
        foreach (Transform pPoint in patrolPoints)
        {
            pPoint.SetParent(null);
        }
    }

    void UpdatePath()
    {
        if (seeker.IsDone())
        {
            seeker.StartPath(transform.position, target.position, OnPathComplete);
        }
    }

    private void Update()
    {
        Patrol();
        if (!target.gameObject.activeSelf) 
        {
            FloatingMovement();
        }

    }
    private void FixedUpdate()
    {
        PlayerDetection();
        AIBehavior();
        FlipSprite();
    }

    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    void AIBehavior()
    {
        if (!bDetectedPlayer || !target.gameObject.activeSelf || path == null)
        {
            return;
        }

        theRB.gravityScale = 0f;

        
        if (currentWaypoint >= path.vectorPath.Count)
        {
            bReachedEndOfPath = true;
            return;
        }
        else
        {
            bReachedEndOfPath = false;
        }
        
        // Can use bReachedEndOfPath for other behavior later

        direction = (path.vectorPath[currentWaypoint] - transform.position).normalized;
        force = direction * speed;
        theRB.AddForce(force);

        float distance = Vector2.Distance(transform.position, path.vectorPath[currentWaypoint]);

        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }
    }    
    void FlipSprite()
    {
        if (bDetectedPlayer)
        {
            if (theRB.velocity.x >= 0.1f) //theRB.velocity.x >= 0.1f  //force.x >= 0.1f
            {
                spriteTransform.localScale = new Vector3(-1f, 1f, 1f);
            }
            else if (theRB.velocity.x <= -0.1f) //theRB.velocity.x <= -0.1f  //force.x <= -0.1f
            {
                spriteTransform.localScale = Vector3.one;
            }
        }
    }


    //Ghostly Floating Behavior
    void FloatingMovement()
    {
        float yValue = transform.position.y + Mathf.Sin(Time.time * frequency) * amplitude * Time.deltaTime;
        transform.position = new Vector3(transform.position.x, yValue, transform.position.z);
    }

    //PlayerDetection
    void PlayerDetection()
    {
        if (path == null)
        {
            return;
        }

        if (path.GetTotalLength() < 90)
        {
            bDetectedPlayer = true;
        }
    }

    //PatrollingBehavior
    void Patrol()
    {
        if (!bDetectedPlayer)
        {
            theRB.gravityScale = 1f;
            if (Mathf.Abs(transform.position.x - patrolPoints[currentPatrolpoint].position.x) > 0.2f)
            {
                if (transform.position.x < patrolPoints[currentPatrolpoint].position.x)
                {
                    theRB.velocity = new Vector2(patrolSpeed, theRB.velocity.y);
                    spriteTransform.localScale = new Vector3(-1f, 1f, 1f);
                }
                else
                {
                    theRB.velocity = new Vector2(-patrolSpeed, theRB.velocity.y);
                    spriteTransform.localScale = Vector3.one;
                }

                if (transform.position.y < patrolPoints[currentPatrolpoint].position.y - 0.5f && theRB.velocity.y < 4f)
                {
                    theRB.velocity = new Vector2(theRB.velocity.x, jumpForce);
                }
            }
            else
            {
                theRB.velocity = new Vector2(0f, theRB.velocity.y);
                waitCounter -= Time.deltaTime;
                if (waitCounter <= 0)
                {
                    waitCounter = waitAtPatrolPoint;
                    currentPatrolpoint++;

                    if (currentPatrolpoint >= patrolPoints.Length)
                    {
                        currentPatrolpoint = 0;
                    }
                }
            }
        }
    }

    public void ReverseImpactForce(float ReverseForceStrength)
    {
        theRB.AddForce(ReverseForceStrength * -direction, ForceMode2D.Impulse);
    }
}
