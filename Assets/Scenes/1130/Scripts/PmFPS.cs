using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PmFPS : MonoBehaviour
{
    public bool canMove = false;

    [Header("Movement Setting")]
    public float moveSpeed = 5f;
    public float boost = 1.5f;
    protected float curBoost = 1f;
    public float jumpForce = 5f;
    public Animator weaponBobAnim;

    [Header("Ground Check Settings")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Audio Settings")]
    //  발소리 오디오 클립..
    public AudioClip _footStep;

    protected Rigidbody rb;
    Vector2 moveInput;
    protected bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        StartCoroutine(CRTPlaySFXFootstep());
    }

    private void Update()
    {
        CheckGround();
        UpdateAnim();
    }

    private void FixedUpdate()
    {
        if (!canMove) return;
        MovePlayer();
    }

    void OnJump()
    {
        if(isGrounded)
            rb.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
    }

    void OnBoost() { curBoost = boost; }
    void OnBoostRelease() { curBoost = 1f; }

    void OnMove(InputValue inputValue)
    {
        moveInput = inputValue.Get<Vector2>();
    }

    void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
    }

    void MovePlayer()
    {
        Vector3 direction = (transform.right * moveInput.x) + (transform.forward * moveInput.y);
    
        direction.Normalize();

        rb.linearVelocity = new Vector3(direction.x * moveSpeed * curBoost, rb.linearVelocity.y, direction.z * moveSpeed * curBoost);
    }

    float spedTimer = 0;
    void UpdateAnim()
    {
        if (Input.GetMouseButton(1)) spedTimer = 0f;
        if (moveInput.sqrMagnitude > 0)
        {
            if (spedTimer < 1)
                spedTimer += Time.deltaTime;
            weaponBobAnim.SetFloat("Speed", Mathf.Clamp(spedTimer, 0, 1f));
        }
        else
        {
            if (spedTimer > 0)
                spedTimer -= Time.deltaTime * 3f;
            weaponBobAnim.SetFloat("Speed", Mathf.Clamp(spedTimer, 0, 1f));
        }
    }

    IEnumerator CRTPlaySFXFootstep()
    {
        while (true)
        {
            if (rb.linearVelocity.sqrMagnitude > 0.1f && isGrounded)
                AudioManager._Inst.PlaySfx(_footStep, curBoost);

            float interval = curBoost > 1f ? 0.25f : 0.5f;

            yield return new WaitForSeconds(interval);
        }
    }
}
