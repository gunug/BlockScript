using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// A helper class to group a button's display name with its corresponding UnityEvent for OnGUI.
/// </summary>
[System.Serializable]
public class ButtonTestEvent
{
    [Tooltip("The name that will be displayed on the button.")]
    public string buttonName;

    [Tooltip("The event that will be invoked when the button is clicked.")]
    public UnityEvent OnClick;
}

/// <summary>
/// Dynamically creates UI buttons for testing purposes using the GUILayout system.
/// </summary>
public class GameTester : MonoBehaviour
{
    [Header("GUI Layout")]
    [Tooltip("The screen area where the buttons will be automatically laid out.")]
    public Rect layoutArea = new Rect(10, 10, 220, 400);

    [Tooltip("The width and height of each button.")]
    public Vector2 buttonSize = new Vector2(200, 30);

    [Tooltip("The font size for the button text.")]
    public int fontSize = 14;
    
    [Header("Button Events")]
    [Tooltip("Define the list of buttons to be created. Set the name and hook up the OnClick event for each.")]
    public ButtonTestEvent[] testEvents;

    // A cached GUIStyle to avoid creating it every frame.
    private GUIStyle _buttonStyle;

    /// <summary>
    /// OnGUI is called for rendering and handling GUI events.
    /// </summary>
    void OnGUI()
    {
        // Create or update the GUIStyle for the buttons.
        // This ensures that changes in the inspector are reflected at runtime.
        if (_buttonStyle == null || _buttonStyle.fontSize != fontSize)
        {
            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = this.fontSize
            };
        }
        
        // Define the area for the automatic layout.
        GUILayout.BeginArea(layoutArea);

        // Iterate through the defined test events array.
        foreach (var testEvent in testEvents)
        {
            // Draw a button using GUILayout. It automatically handles positioning.
            // If it's clicked, GUILayout.Button returns true.
            if (GUILayout.Button(testEvent.buttonName, _buttonStyle, GUILayout.Width(buttonSize.x), GUILayout.Height(buttonSize.y)))
            {
                // If the button is clicked, invoke the corresponding event.
                testEvent.OnClick.Invoke();
            }
        }

        // End the layout area.
        GUILayout.EndArea();
    }
}
