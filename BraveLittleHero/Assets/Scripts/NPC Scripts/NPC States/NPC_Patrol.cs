using System.Collections;
using UnityEngine;

public class NPC_Patrol : MonoBehaviour
{
    public Vector2[] patrolPoints;
    public float speed = 2;

    public float pauseDuration = 1.5f;

    private bool isPaused;
    private int currentPatrolIdex;
    public Vector2 target;

    private Rigidbody2D rb;
    private Animator anim;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        StartCoroutine(SetPatrolPoint());
    }

    void Update()
    {
        if(isPaused)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = ((Vector3)target - transform.position).normalized;
        if(direction.x < 0 && transform.localScale.x > 0 || direction.x > 0 && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(transform.localScale.x*-1, transform.localScale.y, transform.localScale.z);
        }

        rb.linearVelocity = direction * speed;

        if (Vector2.Distance(transform.position, target) < 0.4f) StartCoroutine(SetPatrolPoint());
    }

    IEnumerator SetPatrolPoint()
    {
        isPaused = true;
        anim.Play("Idle");
        yield return new WaitForSeconds(pauseDuration);

        currentPatrolIdex = (currentPatrolIdex + 1) % patrolPoints.Length;
        target = patrolPoints[currentPatrolIdex];
        isPaused = false;

        Vector2 newDirection = ((Vector3)target - transform.position).normalized;

        if (Mathf.Abs(newDirection.y) > Mathf.Abs(newDirection.x))
        {
            if (newDirection.y > 0)
            {
                anim.Play("Walk_Up");
            }
            else
            {
                anim.Play("Walk_Down");
            }
        }
        else
        {
            anim.Play("Walk");
        }
        
        
    }
}
