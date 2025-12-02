using UnityEngine;

/// <summary>
/// A singleton class to hold global game configuration settings, such as environment variables.
/// This allows central management of values used across multiple scripts.
/// </summary>
public class GameConfig : MonoBehaviour
{
    /// <summary>
    /// The static singleton instance of the GameConfig.
    /// </summary>
    public static GameConfig Instance { get; private set; }

    [Header("Global Environment Variables")]
    [Tooltip("The global scale factor affecting block size, grid size, and spacing across the game.")]
    public float globalScale = 1f;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// Implements the singleton pattern.
    /// </summary>
    private void Awake()
    {
        // If an instance of this singleton already exists, destroy this new one.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Set this as the singleton instance.
        Instance = this;

        // Optionally, make this object persist across scene loads.
        DontDestroyOnLoad(gameObject);
    }
}
