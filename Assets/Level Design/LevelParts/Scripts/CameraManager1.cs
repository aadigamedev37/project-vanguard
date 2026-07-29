using Unity.Cinemachine;
using UnityEngine;

public class CameraManager1 : MonoBehaviour
{
    public static CameraManager1 Instance { get; private set; }

    private CinemachineCamera cinemachineCamera;
    private CinemachinePositionComposer positionComposer;
    private Camera mainCamera;

    [Header("Camera Distance")]
    [SerializeField] private bool canChangeCameraDistance = true;
    [SerializeField] private float distanceChangeRate = 5f;

    [Header("Field Of View")]
    [SerializeField] private bool canChangeFOV = true;
    [SerializeField] [Range(40f, 120f)] private float defaultFOV = 103f;
    [SerializeField] private float fovChangeRate = 8f;

    private float targetCameraDistance;
    private float targetFOV;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        cinemachineCamera = GetComponentInChildren<CinemachineCamera>();

        if (cinemachineCamera == null)
        {
            Debug.LogError("No CinemachineCamera found.");
            enabled = false;
            return;
        }

        positionComposer = cinemachineCamera.GetComponent<CinemachinePositionComposer>();

        if (positionComposer == null)
        {
            Debug.LogError("No CinemachinePositionComposer found.");
            enabled = false;
            return;
        }

        mainCamera = Camera.main;

        targetCameraDistance = positionComposer.CameraDistance;
        targetFOV = defaultFOV;

        if (mainCamera != null)
            mainCamera.fieldOfView = defaultFOV;
    }

    private void LateUpdate()
    {
        UpdateCameraDistance();
        UpdateFOV();
    }

    private void UpdateCameraDistance()
    {
        if (!canChangeCameraDistance)
            return;

        positionComposer.CameraDistance = Mathf.MoveTowards(
            positionComposer.CameraDistance,
            targetCameraDistance,
            distanceChangeRate * Time.deltaTime);
    }

    private void UpdateFOV()
    {
        if (!canChangeFOV || mainCamera == null)
            return;

        mainCamera.fieldOfView = Mathf.MoveTowards(
            mainCamera.fieldOfView,
            targetFOV,
            fovChangeRate * Time.deltaTime);
    }

    public void ChangeCameraDistance(float distance)
    {
        targetCameraDistance = distance;
    }

    public void ChangeFOV(float fov)
    {
        targetFOV = Mathf.Clamp(fov, 40f, 120f);
    }   

    public void ResetFOV()
    {
        targetFOV = defaultFOV;
    }
}