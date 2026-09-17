using UnityEngine;
using UnityEngine.InputSystem;

public class TopSpin : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float targetSpeed = 30f; // rad/s, 약 286 RPM
    [SerializeField] private float acceleration = 20f;

    private bool isRelease;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        rb.maxAngularVelocity = targetSpeed;
        rb.angularDamping = 0.02f;
    }

    //private void FixedUpdate()
    //{
    //    if (rb.angularVelocity.y < targetSpeed)
    //        rb.AddTorque(transform.up * acceleration, ForceMode.Acceleration);

    //    Debug.Log($"각속도 {rb.angularVelocity}");
    //}

    public void PickupTop()
    {
        isRelease = false;

        //rb.angularVelocity = Vector3.zero;
    }

    [ContextMenu("회전")]
    public void ReleaseSpin()
    {
        Debug.Log("Release");
        gameObject.transform.rotation = Quaternion.Euler(new Vector3(180f, 0f, 0f));
        rb.AddTorque(transform.up * acceleration, ForceMode.Impulse);

        isRelease = true;
    }

    public void HandSpin()
    {
        Debug.Log("Spin");
        rb.AddTorque(transform.up * acceleration, ForceMode.Impulse);
    }
}
