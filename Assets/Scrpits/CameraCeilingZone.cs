using UnityEngine;

public class CameraCeilingZone : MonoBehaviour
{
    [Header("Indoor Camera Settings")]
    [SerializeField] private Vector3 indoorOffset = new Vector3(0f, 3.5f, -5.5f);

    [SerializeField] private float indoorPitchAngle = 22f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CameraFollow cam = Camera.main?.GetComponent<CameraFollow>();
            if (cam != null)
            {
                cam.EnterCeilingMode(indoorOffset, indoorPitchAngle);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CameraFollow cam = Camera.main?.GetComponent<CameraFollow>();
            if (cam != null)
            {
                cam.ExitCeilingMode();
            }
        }
    }
}