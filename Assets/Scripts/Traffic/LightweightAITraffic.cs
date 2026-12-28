using UnityEngine;

namespace CasablancaBus.Traffic
{
    /// <summary>
    /// Zero-allocation waypoint AI vehicle/pedestrian mover optimized for low-end Android CPUs.
    /// </summary>
    public class LightweightAITraffic : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float cruiseSpeed = 10f;
        [SerializeField] private float turnSpeed = 4.5f;
        [SerializeField] private float obstacleCheckDistance = 7f;
        [SerializeField] private LayerMask obstacleMask = ~0;

        private int currentIndex;

        private void Update()
        {
            if (waypoints == null || waypoints.Length == 0) return;

            // Simple forward raycast to avoid rear-ending the player bus or other AI
            bool blocked = Physics.Raycast(transform.position + Vector3.up * 0.8f, transform.forward, obstacleCheckDistance, obstacleMask);
            float targetSpeed = blocked ? 0f : cruiseSpeed;

            Transform target = waypoints[currentIndex];
            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude < 6.25f) // 2.5m arrival radius
            {
                currentIndex = (currentIndex + 1) % waypoints.Length;
                return;
            }

            if (toTarget.sqrMagnitude > 0.01f)
            {
                Quaternion desiredRot = Quaternion.LookRotation(toTarget.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * turnSpeed);
            }

            transform.position += transform.forward * (targetSpeed * Time.deltaTime);
        }
    }
}
