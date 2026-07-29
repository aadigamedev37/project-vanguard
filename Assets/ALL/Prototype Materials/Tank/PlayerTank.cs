using UnityEngine;

public class PlayerTank : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Gun Data")]
    [SerializeField] private Transform gunPoint;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private GameObject bulletPrefab;



    [Header("MOVEMENT DATA")]
    [SerializeField] private float movespeed;
    [SerializeField] private float rotationSpeed;

    private float verticalInput;
    private float horizontalInput;

    [Header("Tower Data")]
    [SerializeField] private Transform towerTransform;
    [SerializeField] private float towerRotationSpeed;

    [Header("AIM DATA")]
    [SerializeField] private Transform aimTransform;
    [SerializeField] private LayerMask whatisAimMask;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        CheckInputs();

    }

    private void CheckInputs()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Shoot();
        }


        UpdateAim();
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");

        if (verticalInput < 0)
            horizontalInput = -Input.GetAxis("Horizontal");
    }

    private void FixedUpdate()
    {
        ApplyMovement();
        ApplyBodyRotation();
        ApplyTowersRotation();
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, gunPoint.position, gunPoint.rotation);
        bullet.GetComponent<Rigidbody>().linearVelocity = gunPoint.forward * bulletSpeed; 
        Destroy(bullet,7);

    }
    private void ApplyTowersRotation()
    {
        Vector3 direction = aimTransform.position - towerTransform.position;
        direction.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        towerTransform.rotation = Quaternion.RotateTowards(towerTransform.rotation, targetRotation, towerRotationSpeed);
    }

    private void ApplyBodyRotation()
    {
        transform.Rotate(0, horizontalInput * rotationSpeed, 0);
    }

    private void ApplyMovement()
    {
        Vector3 movement = transform.forward * movespeed * verticalInput;
        rb.linearVelocity = movement;
    }

    private void UpdateAim()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, whatisAimMask))
        {
            float fixedY = aimTransform.position.y;
            aimTransform.position = new Vector3 (hit.point.x,fixedY,hit.point.z);
        }
    }

}
