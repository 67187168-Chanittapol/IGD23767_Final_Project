using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    [Header("Next Level Settings")]
    [SerializeField] private string nextSceneName = "F2";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Loading next level: " + nextSceneName);
            SceneManager.LoadScene(nextSceneName);
        }
    }
}