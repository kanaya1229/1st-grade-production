using System.Collections;
using UnityEngine;

public class BossMove : MonoBehaviour
{
    [Header("参照")]
    public Transform player;
    public Animator bossAnim;
    public BossAttackController attackCollider;

    private BossState state;

    [Header("移動")]
    public float walkSpeed = 2.5f;
    public float runSpeed = 5f;
    public float acceleration = 5f;
    public float rotationSpeed = 5f;
    public float runDistance = 10f;
    public float stopDistance = 2f;

    [Header("攻撃")]
    public float attackInterval = 4f;
    public float attackDistance = 4f;
    public float attackDuration = 0.5f;
    public Vector3 PositionStart;

    [Header("攻撃フレーム")]
    public float frameattackDuration = 1f;
    public int hitFrame = 14;
    public int totalFrames = 30;

    private Vector3 velocity;
    private float attackTimer;
    private bool isDead = false;
    private bool isAttacking = false;

    [Header("BGM")]
    public AudioSource EnemyAudio;
    public AudioSource GameAudio;

    void Start()
    {
        PositionStart = transform.position;
        state = GetComponent<BossState>();
    }

    void Update()
    {
        if (player == null || isDead) return;

        attackTimer -= Time.deltaTime;
        float distance = Vector3.Distance(transform.position, player.position);

        // 攻撃開始
        if (!isAttacking && distance <= attackDistance && attackTimer <= 0f)
        {
            StartAttack();
            attackTimer = attackInterval;
        }

        // 攻撃中でない場合
        if (!isAttacking)
        {
            if (attackTimer > 0f)
            {
                // インターバル中は向くだけ
                LookAtPlayer();
            }
            else
            {
                // 通常移動
                HandleMove(distance);
            }
        }

        UpdateAnimation(distance);
    }

    // ================= 攻撃開始 =================
    void StartAttack()
    {
        isAttacking = true;
        velocity = Vector3.zero;

        bossAnim.SetTrigger("BossAttack");
        EnemyAudio.Play();
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        float oneFrameTime = frameattackDuration / totalFrames;
        float hitTime = oneFrameTime * hitFrame;

        // ヒットフレームまで待つ
        yield return new WaitForSeconds(hitTime);

        attackCollider.EnableCollider();

        // 1フレームだけ有効
        yield return new WaitForSeconds(oneFrameTime);

        attackCollider.DisableCollider();

        // モーション残り時間待機
        float remain = frameattackDuration - hitTime - oneFrameTime;
        if (remain > 0)
            yield return new WaitForSeconds(remain);

        isAttacking = false;
    }

    // ================= 移動処理 =================
    void HandleMove(float distance)
    {
        if (distance <= attackDistance)
        {
            velocity = Vector3.zero;
            return;
        }

        Vector3 direction = player.position - transform.position;
        direction.y = 0;
        Vector3 moveDir = direction.normalized;

        float targetSpeed = 0f;
        if (distance > runDistance) targetSpeed = runSpeed;
        else if (distance > stopDistance) targetSpeed = walkSpeed;

        Vector3 targetVelocity = moveDir * targetSpeed;
        velocity = Vector3.MoveTowards(velocity, targetVelocity, acceleration * Time.deltaTime);

        if (moveDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.deltaTime
            );
        }

        transform.position += velocity * Time.deltaTime;
    }

    // ================= 向くだけ =================
    void LookAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction == Vector3.zero) return;

        Quaternion targetRot = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            rotationSpeed * Time.deltaTime
        );
    }

    // ================= アニメーション =================
    void UpdateAnimation(float distance)
    {
        if (isAttacking)
        {
            bossAnim.SetInteger("BossRun", 0);
            return;
        }

        int moveState = 0;
        if (distance > runDistance) moveState = 2;
        else if (distance > stopDistance) moveState = 1;

        bossAnim.SetInteger("BossRun", moveState);
    }

    // ================= 死亡 =================
    public void OnDeath()
    {
        if (isDead) return;

        isDead = true;
        velocity = Vector3.zero;
        state.currentHP = 0;

        bossAnim.SetTrigger("BossDeath");
        GetComponent<Collider>().enabled = false;

        Destroy(gameObject, 5f);
    }
}