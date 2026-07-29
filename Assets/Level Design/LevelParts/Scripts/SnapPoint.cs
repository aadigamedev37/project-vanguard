using UnityEngine;

public enum SnapPointType
{
    Enter,
    Exit
}

[RequireComponent(typeof(BoxCollider))]
public class SnapPoint : MonoBehaviour
{
    public SnapPointType pointType;

    private void OnValidate()
    {
        gameObject.name = "SnapPoint - " + pointType;

        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (pointType != SnapPointType.Enter)
            return;

        if (!other.CompareTag("Player"))
            return;

     
    }
}