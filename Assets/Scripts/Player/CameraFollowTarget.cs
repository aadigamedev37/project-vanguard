using UnityEngine;

public class CameraFollowTarget : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform aim;

    [Header("Camera")]
    [SerializeField] private float forwardOffset = 5f;
    [SerializeField] private float backwardOffset = 2.2f;
    [SerializeField] private float smoothSpeed = 8f;

    [Header("Aim Influence")]
    [SerializeField] private float mouseInfluence = 0.35f;

    private Vector3 velocity;

    private void LateUpdate()
    {
        if (player == null || aim == null)
            return;

        Vector3 aimDirection = aim.position - player.position;
        aimDirection.y = 0;

        if (aimDirection.sqrMagnitude < 0.001f)
            return;

        aimDirection.Normalize();

        Vector2 input = Vector2.zero;

        PlayerMovement movement = player.GetComponent<PlayerMovement>();

        if (movement != null)
            input = movement.moveInput;

        Vector3 moveDirection = new Vector3(input.x, 0, input.y);

        if (moveDirection.sqrMagnitude > 0.001f)
            moveDirection.Normalize();

        float dot = Vector3.Dot(moveDirection, aimDirection);

        float offset =
            Mathf.Lerp(
                backwardOffset,
                forwardOffset,
                Mathf.InverseLerp(-1f, 1f, dot));

        float mouseDistance =
            Vector3.Distance(player.position, aim.position);

        offset = Mathf.Min(
            offset,
            mouseDistance * mouseInfluence);

        Vector3 targetPosition =
            player.position + aimDirection * offset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            0.12f);
    }
}