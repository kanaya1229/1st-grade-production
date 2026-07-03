using System.Collections;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Move Settings")]
    public float walkSpeed = 3f;
    public float dashSpeed = 3f;
    public float acceleration = 5f;
    public float deceleration = 10f;
    public float rotationSpeed = 10f;

    public Transform cameraTransform;
    
    private Vector3 velocity;

    [Header("Attack Settings")]
    public float attackCooldown = 0.5f;
    public float attackDuration = 0.2f;
    public AttackCollider attackCollider; // AttackPointに付いているスクリプト参照
    public Animator playerAnim;
    public AudioSource PlayerAudio;


    private float attackTimer;
    private bool isAttacking = false;

    private void Start()
    {
        dashSpeed += walkSpeed;
    }

    void Update()
    {
        

        HandleAttack();

        if (!isAttacking)
        {
            HandleMove();
        }
    }

    // =========================
    // 攻撃処理
    // =========================
    void HandleAttack()
    {
        if (attackTimer > 0)
            attackTimer -= Time.deltaTime;

        // Debug.Log("Update動いてる");

        if (Input.GetMouseButtonDown(0) && attackTimer <= 0 && !isAttacking)
        {
            Debug.Log("Right Click");
            attackTimer = attackCooldown;
            StartCoroutine(AttackRoutine());
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        playerAnim.SetTrigger("PlayerAttack");
        PlayerAudio.Play();

        yield return null; // 1フレ待つ（ステート更新待ち）

        attackCollider.EnableCollider();
        yield return new WaitForSeconds(attackDuration);
        attackCollider.DisableCollider();

        yield return new WaitForSeconds(0.5f);

        velocity = Vector3.zero;

        Debug.Log("Attack End");
        isAttacking = false;
    }

    // =========================
    // 移動処理
    // =========================
    void HandleMove()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0;
        camRight.y = 0;

        Vector3 inputDir = camForward * v + camRight * h;
        Vector3 moveDir = inputDir.sqrMagnitude > 0.01f ? inputDir.normalized : Vector3.zero;

        bool isDashing = Input.GetKey(KeyCode.LeftShift);
        float targetSpeed = isDashing ? dashSpeed : walkSpeed;

        velocity = moveDir * targetSpeed; // ← 即反映

        if (moveDir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(moveDir); // ← 即回転
        }

        transform.position += velocity * Time.deltaTime;

        int moveState = 0;
        if (moveDir != Vector3.zero)
        {
            moveState = isDashing ? 2 : 1;
        }

        playerAnim.SetInteger("MoveState", moveState);
    }
}
