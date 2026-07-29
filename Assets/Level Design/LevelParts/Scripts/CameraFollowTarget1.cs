using UnityEngine;

public class CameraFollowTarget1 : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform aim;

    [Header("Camera")]
    [SerializeField] private float maxOffset = 3.5f;
    [SerializeField] private float smoothSpeed = 8f;

    [Header("Aim")]
    [SerializeField] private float mouseInfluence = 0.35f;

    private void LateUpdate()
    {
        if (player == null || aim == null)
            return;

        Vector3 aimDirection = aim.position - player.position;
        aimDirection.y = 0;

        if (aimDirection.sqrMagnitude < 0.001f)
            return;

        aimDirection.Normalize();

        float mouseDistance = Vector3.Distance(player.position, aim.position);

        float offset =
            Mathf.Clamp(
                mouseDistance * mouseInfluence,
                0,
                maxOffset);

        Vector3 desiredPosition =
            player.position +
            aimDirection * offset;

        transform.position =
            Vector3.Lerp(
                transform.position,
                desiredPosition,
                smoothSpeed * Time.deltaTime);
    }
}