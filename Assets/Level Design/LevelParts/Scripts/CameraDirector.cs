using UnityEngine;

public class CameraDirector : MonoBehaviour
{
    public static CameraDirector Instance;
    private float currentYaw = 0f;


    [Header("References")]
    [SerializeField] private Transform cameraRig;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 180f;

    private float targetYaw;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        targetYaw = cameraRig.eulerAngles.y;
    }

    private void Update()
    {
        RotateCamera();

        if (Input.GetKeyDown(KeyCode.T))
        {
            currentYaw = Mathf.Repeat(currentYaw + 90f, 360f);
            RotateTo(currentYaw);
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            currentYaw = Mathf.Repeat(currentYaw - 90f, 360f);
            RotateTo(currentYaw);
        }
    }

    private void RotateCamera()
    {
        float currentYaw = cameraRig.eulerAngles.y;

        float newYaw = Mathf.MoveTowardsAngle(
            currentYaw,
            targetYaw,
            rotationSpeed * Time.deltaTime);

        cameraRig.rotation = Quaternion.Euler(0f, newYaw, 0f);
    }

    public void RotateTo(float yaw)
    {
        targetYaw = yaw;
    }

    public void RotateBy(float amount)
    {
        targetYaw += amount;
    }
}