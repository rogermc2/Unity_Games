using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day/Night Settings")]
    [Tooltip("Duration of a complete day/night cycle in seconds")]
    [Min(0.1f)]
    public float dayDuration = 120.0f;

    void Update()
    {
        float rotationSpeed = 360.0f / dayDuration;

        transform.Rotate(
            Vector3.right,
            rotationSpeed * Time.deltaTime,
            Space.World
        );
    }
}
