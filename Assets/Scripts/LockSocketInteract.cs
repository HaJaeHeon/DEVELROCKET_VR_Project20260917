using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class LockSocketInteract : XRSocketInteractor
{
    [SerializeField] Lock m_Lock;

    public Lock keychainLock
    {
        get => m_Lock;
        set => m_Lock = value;
    }

    public override bool CanHover(IXRHoverInteractable interactable)
    {
        if (!base.CanHover(interactable))
            return false;

        var keyChain = interactable.transform.GetComponent<IKeyChain>();
        return m_Lock.CanUnlock(keyChain);
    }

    public override bool CanSelect(IXRSelectInteractable interactable)
    {
        if (!base.CanSelect(interactable))
            return false;

        var keyChain = interactable.transform.GetComponent<IKeyChain>();
        return m_Lock.CanUnlock(keyChain);
    }
}
