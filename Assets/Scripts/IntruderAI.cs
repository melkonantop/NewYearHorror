using UnityEngine;

public class IntruderAI : MonoBehaviour
{
    public Transform player;
    public Transform[] patrolPoints;
    public float patrolSpeed = 1.15f;
    public float chaseSpeed = 2.4f;
    public float sightDistance = 7f;
    public float sightAngle = 75f;
    public float hearingDistance = 5f;

    private int patrolIndex;
    private bool alerted;
    private bool active;
    private float alertTimer;

    public bool IsActive => active;

    void Start()
    {
        Renderer body = GetComponent<Renderer>();
        if (body != null) body.enabled = false;
        if (player == null)
        {
            PlayerController found = FindObjectOfType<PlayerController>();
            if (found != null) player = found.transform;
        }
    }

    public void Activate()
    {
        active = true;
        Renderer body = GetComponent<Renderer>();
        if (body != null) body.enabled = true;
    }

    void Update()
    {
        if (!active || player == null) return;

        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller == null) return;

        Vector3 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;
        bool blocked = Physics.Raycast(transform.position + Vector3.up * 1.5f,
            toPlayer.normalized, Mathf.Max(0.1f, distance - 0.45f), LayerMask.GetMask("Default"));
        bool visible = (!controller.IsHidden || !controller.IsHiddenSafe) && !blocked &&
            distance <= sightDistance &&
            Vector3.Angle(transform.forward, toPlayer) <= sightAngle;

        if (visible || ((!controller.IsHidden || !controller.IsHiddenSafe) && controller.IsRunning && distance < hearingDistance))
        {
            alerted = true;
            alertTimer = 4f;
        }

        if (alerted)
        {
            if (!controller.IsHiddenSafe)
                transform.position = Vector3.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            else
                alertTimer -= Time.deltaTime;

            if (alertTimer <= 0f) alerted = false;
            FacePlayer();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        Transform target = patrolPoints[patrolIndex];
        transform.position = Vector3.MoveTowards(transform.position, target.position, patrolSpeed * Time.deltaTime);
        Vector3 direction = target.position - transform.position;
        if (direction.sqrMagnitude > 0.05f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 3f);
        if (Vector3.Distance(transform.position, target.position) < 0.25f)
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5f);
    }
}
