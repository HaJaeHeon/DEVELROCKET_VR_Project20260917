using System;
using UnityEngine;

public enum KeyType
{
    Top,
    Middle,
    Bottom,
}

[CreateAssetMenuAttribute(menuName = "XR/Key Lock System/Key")]
public class KeySO : ScriptableObject
{
    public KeyType keyTypeValue;
}
