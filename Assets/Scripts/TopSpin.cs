using UnityEngine;

public class TopSpin : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float targetSpeed = 30f; // rad/s, 약 286 RPM
    [SerializeField] private float acceleration = 20f;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        rb.maxAngularVelocity = targetSpeed;
        rb.angularDamping = 0.02f;
    }

    [ContextMenu("회전")]
    public void ReleaseSpin()
    {
        Debug.Log("Release");
        gameObject.transform.rotation = Quaternion.Euler(new Vector3(180f, 0f, 0f));
        rb.AddTorque(transform.up * acceleration, ForceMode.Impulse);
    }

    public void HandSpin()
    {
        Debug.Log("Spin");
        rb.AddTorque(transform.up * acceleration, ForceMode.Impulse);
    }
}
