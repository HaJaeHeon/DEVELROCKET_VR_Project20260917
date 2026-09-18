using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Lock : MonoBehaviour
{
    [SerializeField]
    private List<KeySO> m_RequiredKeys;

    public List<KeySO> requiredKeys => m_RequiredKeys;
    [SerializeField] private KeyType matchingKeyType;

    public bool CanUnlock(IKeyChain keychain)
    {
        if (keychain == null)
            return m_RequiredKeys.Count == 0;

        foreach (var requiredKey in m_RequiredKeys)
        {
            if (requiredKey == null)
                continue;

            if (!keychain.Contains(requiredKey))
                return false;

            if (!keychain.MyKeyType(matchingKeyType))
                return false;
        }

        return true;
    }
}

