using UnityEngine;

public class MonsterPatrol : MonoBehaviour
{
    public float speed = 1f;
    public float waitTime = 1f;
    public Transform[] waypoints;

    private int currentWaypointIndex = 0;
    private float waitTimer = 0f;
    private Rigidbody rb;
    private MonsterAudio monsterAudio;
    private Vector3 lastStepPosition;
    private float stepDistance = 0.8f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        monsterAudio = GetComponent<MonsterAudio>();
        lastStepPosition = transform.position;

        if (rb == null)
        {
            enabled = false;
            return;
        }

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        if (waypoints.Length == 0 || rb.isKinematic) return;

        Vector3 target = waypoints[currentWaypointIndex].position;
        Vector3 flatTarget = new Vector3(target.x, transform.position.y, target.z);
        Vector3 direction = (flatTarget - transform.position).normalized;

        rb.MovePosition(transform.position + direction * speed * Time.fixedDeltaTime);

        if (monsterAudio != null &&
            Vector3.Distance(transform.position, lastStepPosition) > stepDistance)
        {
            monsterAudio.PlayStep();
            lastStepPosition = transform.position;
        }

        if (Vector3.Distance(transform.position, flatTarget) < 0.5f)
        {
            waitTimer += Time.fixedDeltaTime;
            rb.velocity = Vector3.zero;

            if (waitTimer >= waitTime)
            {
                waitTimer = 0f;
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            }
        }
    }
}