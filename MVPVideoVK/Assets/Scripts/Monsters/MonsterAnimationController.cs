using UnityEngine;

public class MonsterAnimationController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody rb;
    private MonsterAudio monsterAudio;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        monsterAudio = GetComponent<MonsterAudio>();

        if (animator == null)
            Debug.LogError("Animator не найден на монстре!");
    }

    public void OnGetHit()
    {
        animator?.SetTrigger("GetHit");
        if (monsterAudio != null)
            monsterAudio.PlayHit();
    }

    public void OnDie()
    {
        animator?.SetTrigger("Die");

        if (monsterAudio != null)
            monsterAudio.PlayDeath();
    }

    void Update()
    {
        if (rb != null && animator != null)
        {
            float speed = rb.velocity.magnitude;
            bool isMoving = speed > 0.1f;

            animator.SetBool("IsMoving", isMoving);
            animator.SetFloat("MoveSpeed", speed);
        }
    }
}