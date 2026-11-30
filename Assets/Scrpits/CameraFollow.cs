using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private bool autoFindPlayer = true;

    [Header("Position & Rotation")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 15f, -10f);
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private float rotationSmoothSpeed = 5f;

    private Vector3 defaultOffset;
    private Vector3 targetOffset;
    private float defaultPitchAngle;
    private float targetPitchAngle;
    private float targetYAngle;

    private void Start()
    {
        if (target == null && autoFindPlayer)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }

        defaultOffset = offset;
        targetOffset = offset;
        defaultPitchAngle = transform.eulerAngles.x;
        targetPitchAngle = defaultPitchAngle;
        targetYAngle = transform.eulerAngles.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        offset = Vector3.Lerp(offset, targetOffset, smoothSpeed * Time.deltaTime);

        Quaternion yawRotation = Quaternion.Euler(0f, targetYAngle, 0f);
        Vector3 rotatedOffset = yawRotation * offset;

        Vector3 desiredPosition = target.position + rotatedOffset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        Quaternion desiredRotation = Quaternion.Euler(targetPitchAngle, targetYAngle, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmoothSpeed * Time.deltaTime);
    }

    public void SetCameraAngle(float newYAngle)
    {
        targetYAngle = newYAngle;
    }
    public void EnterCeilingMode(Vector3 indoorOffset, float indoorPitchAngle)
    {
        targetOffset = indoorOffset;
        targetPitchAngle = indoorPitchAngle;
    }

    public void ExitCeilingMode()
    {
        targetOffset = defaultOffset;
        targetPitchAngle = defaultPitchAngle;
    }
}