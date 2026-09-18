using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SocketHoverController : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor socket;

    private void Awake()
    {
        if (socket == null)
            socket = GetComponent<XRSocketInteractor>();
    }

    private void OnEnable()
    {
        socket.selectEntered.AddListener(OnSelected);
        socket.selectExited.AddListener(OnDeselected);
    }

    private void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnSelected);
        socket.selectExited.RemoveListener(OnDeselected);
    }

    private void OnSelected(SelectEnterEventArgs args)
    {
        socket.showInteractableHoverMeshes = false;
    }

    private void OnDeselected(SelectExitEventArgs args)
    {
        socket.showInteractableHoverMeshes = true;
    }
}
