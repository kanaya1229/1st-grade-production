using UnityEngine;

public class AttackCollider : MonoBehaviour
{
    private Collider col;
    private PlayerState playerState;

    void Awake()
    {
        col = GetComponent<Collider>();

        if (col == null)
        {
            Debug.LogError("PlayerAttackCollider: Collider‚ª‚ ‚è‚Ü‚¹‚ñI");
            return;
        }

        col.enabled = false;

        playerState = GetComponentInParent<PlayerState>();

        if (playerState == null)
        {
            Debug.LogError("PlayerState‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI");
        }
    }

    public void EnableCollider()
    {
        col.enabled = true;
    }

    public void DisableCollider()
    {
        col.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        IDamageable damageable = other.GetComponent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(playerState.attackPower);
        }
    }
}