using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TopSpin : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private float targetSpeed = 30f; // rad/s, 약 286 RPM
    [SerializeField] private float acceleration = 20f;

    private bool spinRequested;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;

        if (grabInteractable == null)
            grabInteractable = GetComponent<XRGrabInteractable>();

        rb.maxAngularVelocity = targetSpeed;
        rb.angularDamping = 0.02f;
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
            grabInteractable.activated.AddListener(OnActivated);
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
            grabInteractable.activated.RemoveListener(OnActivated);
    }

    private void OnActivated(ActivateEventArgs args)
    {
        if (!grabInteractable.isSelected)
            return;

        if (grabInteractable.interactionManager == null)
            return;

        spinRequested = true;
        grabInteractable.interactionManager.CancelInteractableSelection(
            (IXRSelectInteractable)grabInteractable);

        // Select Exited may invoke ReleaseSpin synchronously. Calling it here
        // as well is safe because ReleaseSpin consumes spinRequested once.
        ReleaseSpin();
    }

    [ContextMenu("회전")]
    public void ReleaseSpin()
    {
        if (!spinRequested)
            return;

        spinRequested = false;
        rb.isKinematic = false;
        Debug.Log("Release");
        gameObject.transform.rotation = Quaternion.Euler(new Vector3(180f, 0f, 0f));
        rb.AddTorque(transform.up * acceleration, ForceMode.Impulse);

        PlayLogics.Instance.userObject = this.gameObject;
        PlayLogics.Instance.isShoot = true;
    }
    public void EnemySpin()
    {
        rb.AddTorque(transform.up * acceleration, ForceMode.Impulse);
    }

    public void HandSpin()
    {
        Debug.Log("Spin");
        rb.AddTorque(transform.up * acceleration, ForceMode.Impulse);
    }
}
