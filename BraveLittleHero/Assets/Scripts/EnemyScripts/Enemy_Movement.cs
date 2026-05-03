using UnityEngine;

public class Enemy_Movement : MonoBehaviour
{
    public float speed;
    public int facingDirection = -1;
    private EnemyState enemyState;

    public float attackRange = 2;
    public float attackCooldown = 2;
    public float playerDetectRange = 5;
    public Transform detectionPoint;
    public LayerMask playerLayer;

    public float attackCooldownTimer = 2;

    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;

    private Vector2 startPosition;
    private int startFacingDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        startPosition = transform.position;

        startFacingDirection = facingDirection;

        ChangeState(EnemyState.Idle);

    }

    // Update is called once per frame
    void Update()
    {
        if (enemyState == EnemyState.Dead)
        {
            return;
        }

        if (enemyState != EnemyState.Knockback)
        {
            CheckForPlayer();
            if (attackCooldownTimer > 0)
            {
                attackCooldownTimer -= Time.deltaTime;
            }
            if (enemyState == EnemyState.Chasing)
            {
                Chase();
            }
            else if (enemyState == EnemyState.Attacking)
            {
                rb.linearVelocity = Vector2.zero;
            }
            else if (enemyState == EnemyState.Returning)
            {
                ReturnToStart();
            }
        }
    }

    void Chase()
    {
        float distanceX = player.position.x - transform.position.x;

        if (player.position.x > transform.position.x && facingDirection == -1 ||
                player.position.x < transform.position.x && facingDirection == 1)
        {
            Flip();
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }

    void ReturnToStart()
    {
        if (startPosition.x > transform.position.x && facingDirection == -1 ||
            startPosition.x < transform.position.x && facingDirection == 1)
        {
            Flip();
        }

        Vector2 direction = (startPosition - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * speed;

        
        if (Vector2.Distance(transform.position, startPosition) <= 0.1f)
        {
            rb.linearVelocity = Vector2.zero;
            transform.position = startPosition;

            if (facingDirection != startFacingDirection)
            {
                Flip();
            }

            ChangeState(EnemyState.Idle);
        }
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x*-1, transform.localScale.y, transform.localScale.z);
    }

    private void CheckForPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, playerDetectRange, playerLayer);

        if (hits.Length > 0)
        {
            player = hits[0].transform;

            //if the player is in attack range AND cd is rdy
            if (Vector2.Distance(transform.position, player.position) <= attackRange && attackCooldownTimer <= 0)
            {
                attackCooldownTimer = attackCooldown;
                ChangeState(EnemyState.Attacking);
            }
            else if(Vector2.Distance(transform.position, player.position) > attackRange && enemyState != EnemyState.Attacking)
            {
                ChangeState(EnemyState.Chasing);
            }

        }
        else
        {
            if (enemyState == EnemyState.Chasing || enemyState == EnemyState.Attacking)
            {
                ChangeState(EnemyState.Returning);
            }
            
            else if (enemyState == EnemyState.Idle && Vector2.Distance(transform.position, startPosition) > 0.1f)
            {
                ChangeState(EnemyState.Returning);
            }
        }
            
        
    }

    public void ChangeState(EnemyState newState)
    {
        if (enemyState == EnemyState.Dead) return;
        //Exit current anim
        if (enemyState == EnemyState.Idle) anim.SetBool("isIdle", false);
        else if (enemyState == EnemyState.Chasing) anim.SetBool("isChasing", false);
        else if (enemyState == EnemyState.Attacking) anim.SetBool("isAttacking", false);
        else if (enemyState == EnemyState.Returning) anim.SetBool("isChasing", false);
        
        //Update our current state
        enemyState = newState;
        
        //Update new anim
        if (enemyState == EnemyState.Idle) anim.SetBool("isIdle", true);
        else if (enemyState == EnemyState.Chasing) anim.SetBool("isChasing", true);
        else if (enemyState == EnemyState.Attacking) anim.SetBool("isAttacking", true);
        else if (enemyState == EnemyState.Returning) anim.SetBool("isChasing", true);
        else if (enemyState == EnemyState.Dead)
        {
            anim.SetBool("isDead", true);
            rb.linearVelocity = Vector2.zero;
            Collider2D coll = GetComponent<Collider2D>();
            if (coll != null) coll.enabled = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(detectionPoint.position, playerDetectRange);
    }
}


public enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
    Knockback,
    Returning,
    Dead,
    Hit
}
