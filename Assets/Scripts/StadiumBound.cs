using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class StadiumBound : MonoBehaviour
{
    [SerializeField] private float exitConfirmTime = 0.2f;
    [SerializeField] private GameType stadiumType;

    private BoxCollider boundary;

    private void Awake()
    {
        boundary = GetComponent<BoxCollider>();

        if (!boundary.isTrigger)
            Debug.LogWarning($"{name}의 Box Collider에서 Is Trigger를 켜야 장외 판정이 동작합니다.", this);
    }

    private void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;

        if (rb == null)
            return;

        StartCoroutine(CheckOutside(rb));
    }

    private IEnumerator CheckOutside(Rigidbody rb)
    {
        yield return new WaitForSeconds(exitConfirmTime);

        if (rb == null || PlayLogics.Instance == null || PlayLogics.Instance.isSpinOver)
            yield break;

        if (ContainsWorldPoint(rb.worldCenterOfMass))
            yield break;

        PlayLogics.Instance.TopExitedArena(rb.gameObject, stadiumType);
    }

    private bool ContainsWorldPoint(Vector3 worldPoint)
    {
        Vector3 localPoint = boundary.transform.InverseTransformPoint(worldPoint);
        Vector3 offsetFromCenter = localPoint - boundary.center;
        Vector3 halfSize = boundary.size * 0.5f;

        return Mathf.Abs(offsetFromCenter.x) <= halfSize.x &&
               Mathf.Abs(offsetFromCenter.y) <= halfSize.y &&
               Mathf.Abs(offsetFromCenter.z) <= halfSize.z;
    }

    private void OnValidate()
    {
        exitConfirmTime = Mathf.Max(0f, exitConfirmTime);
    }
}
