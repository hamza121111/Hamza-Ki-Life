using UnityEngine;

// Lightweight school-life NPC: students and teachers walk between simple campus waypoints.
public class SchoolNPC : MonoBehaviour
{
    public string characterName;
    public bool isTeacher;
    public float moveSpeed = 1.15f;
    public Vector3[] route;
    int targetIndex;
    float waitTimer;
    void Update()
    {
        if (route == null || route.Length == 0) return;
        if (waitTimer > 0) { waitTimer -= Time.deltaTime; return; }
        Vector3 target = route[targetIndex];
        Vector3 delta = target - transform.position;
        delta.y = 0;
        if (delta.magnitude < 0.35f)
        {
            targetIndex = (targetIndex + 1) % route.Length;
            waitTimer = Random.Range(0.4f, 2.2f);
            return;
        }
        Vector3 dir = delta.normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 7f * Time.deltaTime);
    }
}
