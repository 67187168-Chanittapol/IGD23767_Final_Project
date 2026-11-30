using UnityEngine;

public class CameraTurnZone : MonoBehaviour
{
    [Header("Camera Angle Settings")]
    [Tooltip("มุมองศาของถนน0 = ตรง, 90 = เลี้ยวขวา, -90 = เลี้ยวซ้าย")]
    [SerializeField] private float roadYAngle = 90f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CameraFollow cam = Camera.main?.GetComponent<CameraFollow>();
            if (cam != null)
            {
                cam.SetCameraAngle(roadYAngle);
            }
        }
    }
}