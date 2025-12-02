using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Automatically sets up essential game components if they are missing,
/// such as the EventSystem and Physics2DRaycaster on the Main Camera,
/// to ensure proper functioning of UI and drag-and-drop interactions.
/// </summary>
public class GameSetter : MonoBehaviour
{
    private void Awake()
    {
        // 1. Ensure an EventSystem exists in the scene.
        EventSystem eventSystem = FindObjectOfType<EventSystem>();
        if (eventSystem == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
            Debug.Log("GameSetter: Created missing EventSystem and StandaloneInputModule.");
        }

        // 2. Ensure the Main Camera has a Physics2DRaycaster.
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("GameSetter: No Main Camera found in the scene. Cannot add Physics2DRaycaster.");
            return;
        }

        Physics2DRaycaster raycaster = mainCamera.GetComponent<Physics2DRaycaster>();
        if (raycaster == null)
        {
            mainCamera.gameObject.AddComponent<Physics2DRaycaster>();
            Debug.Log("GameSetter: Added Physics2DRaycaster to Main Camera.");
        }
    }
}
