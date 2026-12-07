using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

public class EnemyFPS : MonoBehaviour
{
    [Header("stat setting")]
    public int health = 100;

    [Header("Hit Effect Settings")]
    public Material hitMaterial;
    Renderer renderer;
    Material originMaterial;

    NavMeshAgent navAgent;

    [Header("AI setting")]
    public int curPointIdx = 0;
    public Vector3 curTargetPos;
    public float posThreshold = 1.0f;
    public float idleTime = 3f;
    public float attackDist = 7f;
    public float maxVisionDist = 15f;
    public float minChasingHealth = 30f;
    public float eyeHeight = 1.5f;

    [Header("Patrol & Player References")]
    // 순찰 지점 트랜스폼 배열..
    public Transform[] patrolPoints;

    private Animator animator;

    //  대기 시간 카운터 변수..
    float idleTimeCounter;

    //  플레이어의 트랜스폼..
    protected Transform playerTransform;

    //  플레이어가 보이는지 체크..
    bool canSeePlayer;

    //  플레이어가 시야에서 사라지기전 마지막 확인 위치..
    Vector3 lastKnownPlyerPos;

    [Header("Enemy Gun Setting")]
    public GameObject bulletPrefeb;
    public Transform bulletSpawnPoint;
    public GameObject weaponFlash;
    public AudioClip _shootSfx;

    public float spread = 0.3f;
    public float fireRate;

    protected float lastShotTime = 0f;

    public enum eSTATE
    {
        IDLE,       //  대기..
        PATROLLING, //  순찰..
        CHASING,    //  추적..
        ATTACKING   //  공격..
    }

    public eSTATE _eCurState = eSTATE.IDLE;

    protected Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
        animator = GetComponentInChildren<Animator>();
        /*
        renderer = GetComponent<Renderer>();

        
        originMaterial = renderer.material;
        */
        navAgent = GetComponent<NavMeshAgent>();

        playerTransform = GameObject.FindWithTag("Player").GetComponent<Transform>();

        GameObject patrolPointParent = GameObject.FindWithTag("PatrolPoints");
        patrolPoints = patrolPointParent
            .GetComponentsInChildren<Transform>()
            .Where(t => t != patrolPointParent.transform).ToArray();
            
        idleTimeCounter = idleTime;

        if (patrolPoints != null && patrolPoints.Length > 0) {
            curTargetPos = patrolPoints[curPointIdx].position;
        }

        rb.useGravity = false;
    }

    private void Update()
    {
        LookForPlayer();

        animator.SetFloat("Speed", navAgent.velocity.magnitude);

        switch(_eCurState)
        {
            case eSTATE.IDLE: DoIdle(); break;
            case eSTATE.PATROLLING: DoPatrolling(); break;
            case eSTATE.ATTACKING: DoAttacking(); break;
            case eSTATE.CHASING: DoChase(); break;
        }

        rb.linearVelocity = Vector3.zero;

        LookAtPlayer();
        SetLastKnownPlayerPos();
    }

    void LookForPlayer()
    {
        Vector3 dirToPlayer = playerTransform.position - transform.position + Vector3.down * eyeHeight;
        dirToPlayer.Normalize();

        Debug.DrawRay(transform.position + (Vector3.up * eyeHeight), dirToPlayer * maxVisionDist);
        if (Physics.Raycast(transform.position + (Vector3.up * eyeHeight), dirToPlayer, out RaycastHit hitInfo, maxVisionDist))
        {
            canSeePlayer = hitInfo.transform == playerTransform;

            if (canSeePlayer && _eCurState != eSTATE.ATTACKING)
            {
                _eCurState = eSTATE.CHASING;
            }
        }
    }
    private void LookAtPlayer()
    {
        // y축 수정 팔 각도 전환
        transform.LookAt(new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z));
    }

    private void SetLastKnownPlayerPos()
    {
        if (canSeePlayer)
            lastKnownPlyerPos = playerTransform.position;
    }

    private void DoAttacking()
    {
        idleTimeCounter = idleTime;
        navAgent.ResetPath();

        Shoot();

        if(Vector3.Distance(transform.position, playerTransform.position) > attackDist || canSeePlayer){
            if (health < minChasingHealth)
            {
                _eCurState = eSTATE.PATROLLING;
            }
            else
                _eCurState = eSTATE.CHASING;
        }
    }

    private void DoIdle()
    {
        navAgent.ResetPath();

        idleTimeCounter -= Time.deltaTime;

        if ( idleTimeCounter < 0)
        {
            _eCurState = eSTATE.PATROLLING;
            idleTimeCounter = idleTime;
        }
    }

    private void DoPatrolling()
    {
        if (Vector3.Distance(curTargetPos, transform.position) < posThreshold)
        {
            float chance = Random.Range(0, 100);

            if( chance < 10)
            {
                _eCurState = eSTATE.IDLE;
                return;
            }
            curPointIdx++;
            curTargetPos = patrolPoints[curPointIdx % patrolPoints.Length].position;

        }
        else
        {
            navAgent.SetDestination(curTargetPos);
        }
    }

    private void DoChase()
    {
        idleTimeCounter = idleTime;

        if (navAgent.enabled == false) return;

        navAgent.SetDestination(lastKnownPlyerPos);

        float curDist = Vector3.Distance(transform.position, playerTransform.position);

        if (health < minChasingHealth)
            _eCurState = eSTATE.PATROLLING;

        else if (curDist <= attackDist && canSeePlayer)
            _eCurState = eSTATE.ATTACKING;

        else if (curDist > maxVisionDist && canSeePlayer)
            _eCurState = eSTATE.PATROLLING;

        else if (curDist < posThreshold && !canSeePlayer)
            _eCurState = eSTATE.PATROLLING;
    }

    private void Shoot()
    {
        if (Time.time > lastShotTime + fireRate)
        {
            Vector3 dirToPlayer = playerTransform.position - transform.position;

            dirToPlayer.Normalize();

            Quaternion bulletRot = Quaternion.LookRotation(dirToPlayer);

            float maxInaccuracy = 10f;
            float currentInaccuracy = spread * maxInaccuracy;

            float randomYaw = Random.Range(-currentInaccuracy, currentInaccuracy);
            float randomPitch = Random.Range(-currentInaccuracy, currentInaccuracy);

            bulletRot *= Quaternion.Euler(randomPitch, randomYaw, 0f);

            AudioManager._Inst.PlaySfx(_shootSfx, 0.3f);
            Instantiate(bulletPrefeb, bulletSpawnPoint.position, bulletRot);
            Instantiate(weaponFlash, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        
            lastShotTime = Time.time;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (enabled is false) return;

        if (collision.gameObject.CompareTag("Bullet"))
        {
            if(collision.gameObject.TryGetComponent(out BulletFPS b))
            {
                health -= b.damage;
            }
            
            

            if (health <= 0) Dead();
            else StartCoroutine(CRTBlink());
        }
    }

    private void Dead()
    {
        animator.SetBool("isDead", true);
        navAgent.enabled = false;
        animator.SetLayerWeight(1, 0);
        rb.freezeRotation = false;
        rb.isKinematic = false;
        rb.useGravity = true;
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x - 10f,
            transform.rotation.eulerAngles.y,
            transform.rotation.eulerAngles.z);
        enabled = false;

        GMFPS.instance.EnemyKilled();
        Destroy(gameObject, 5f);
    }


    private IEnumerator CRTBlink()
    {
        animator.SetLayerWeight(2, 1);
        if(Random.Range(1f,0f) > 0.5f)
        {
            animator.SetTrigger("Hit");
        }
        else
        {
            animator.SetTrigger("HitHead");
        }

            yield return new WaitForSeconds(0.1f);

        animator.SetLayerWeight(2, 0);
    }
}
