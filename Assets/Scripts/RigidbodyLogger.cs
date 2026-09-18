using UnityEngine;

public class RigidbodyLogger : MonoBehaviour
{
    [SerializeField] private bool showPhysicsLog = true;
    [SerializeField] private float logInterval = 0.2f;
    [SerializeField] private Rigidbody rb;

    private float nextLogTime;

    private void FixedUpdate()
    {
        if (!showPhysicsLog || Time.time < nextLogTime)
            return;

        nextLogTime = Time.time + logInterval;

        float linearSpeed = rb.linearVelocity.magnitude;
        float angularSpeed = rb.angularVelocity.magnitude;
        float rpm = angularSpeed * 60f / (2f * Mathf.PI);

        Debug.Log(
            $"[{name}] " +
            $"Linear Velocity: {rb.linearVelocity} | " +
            $"Linear Speed: {linearSpeed:F2} m/s | " +
            $"Angular Velocity: {rb.angularVelocity} | " +
            $"Angular Speed: {angularSpeed:F2} rad/s | " +
            $"RPM: {rpm:F0}"
        );
    }
}
