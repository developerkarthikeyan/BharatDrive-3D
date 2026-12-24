using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.World
{
    public enum TrafficType
    {
        Sedan,
        Truck,
        TnstcBus
    }

    /// <summary>
    /// Lightweight Indian Left-Lane Traffic AI following Tamil Nadu highway splines
    /// with forward raycast braking.
    /// </summary>
    public class TrafficVehicleAI : MonoBehaviour
    {
        public TrafficType vehicleType = TrafficType.Sedan;
        public float cruiseSpeedMs = 16f; // ~58 km/h
        public float laneOffsetMeters = -3.0f; // Indian Left-Hand Traffic!

        private List<Vector3> _path;
        private int _waypointIdx;
        private float _currentSpeed;

        public void InitPath(List<Vector3> points, int startIndex, bool reverseDirection)
        {
            if (points == null || points.Count < 2) return;
            _path = new List<Vector3>(points);
            if (reverseDirection)
            {
                _path.Reverse();
                _waypointIdx = Mathf.Clamp(_path.Count - 1 - startIndex, 0, _path.Count - 2);
            }
            else
            {
                _waypointIdx = Mathf.Clamp(startIndex, 0, _path.Count - 2);
            }

            Vector3 p = _path[_waypointIdx];
            Vector3 next = _path[_waypointIdx + 1];
            Vector3 fwd = (next - p).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized;
            transform.position = p + right * laneOffsetMeters + Vector3.up * 0.6f;
            if (fwd.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(fwd);
        }

        private void Update()
        {
            if (_path == null || _path.Count < 2) return;

            // Obstacle check ahead
            bool blocked = Physics.Raycast(transform.position + Vector3.up * 0.8f, transform.forward, 14f);
            float targetSpeed = blocked ? 0f : cruiseSpeedMs;
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, targetSpeed, Time.deltaTime * 8f);

            Vector3 target = _path[_waypointIdx + 1];
            Vector3 segFwd = (target - _path[_waypointIdx]).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, segFwd).normalized;
            Vector3 laneTarget = target + right * laneOffsetMeters + Vector3.up * 0.6f;

            Vector3 toTarget = laneTarget - transform.position;
            toTarget.y = 0f;
            if (toTarget.magnitude < 4f)
            {
                _waypointIdx = (_waypointIdx + 1) % (_path.Count - 1);
            }
            else if (toTarget.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(toTarget.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 4f);
            }

            transform.position += transform.forward * (_currentSpeed * Time.deltaTime);
            // Smooth Y follow
            transform.position = new Vector3(transform.position.x, Mathf.Lerp(transform.position.y, target.y + 0.6f, Time.deltaTime * 5f), transform.position.z);
        }
    }
}
