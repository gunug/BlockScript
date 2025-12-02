using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages a grid of slots, each capable of holding a Pentomino block.
/// Uses a PentominoController as a factory to generate the blocks.
/// Keeps track of occupied slots.
/// </summary>
public class PentominoSlot : MonoBehaviour
{
    [Header("Grid Settings")]
    [Tooltip("The number of rows in the slot grid.")]
    public int rows = 3;

    [Tooltip("The number of columns in the slot grid.")]
    public int cols = 3;

    [Header("Pentomino Settings")]
    [Tooltip("The factory responsible for creating pentomino blocks.")]
    public PentominoController pentominoFactory;

    [Tooltip("The base distance between the center of each slot. This value will be multiplied by the globalScale.")]
    public float baseSpacing = 5f;

    [Header("Slot Visuals")]
    [Tooltip("The sprite to use for the background of each slot.")]
    public Sprite slotSprite;
    [Tooltip("The color to tint the slot sprites.")]
    public Color slotColor = Color.white;


    // Stores the GameObject that occupies each slot.
    private GameObject[,] _slotOccupants;
    // A container for the slot background visuals to keep the hierarchy clean.
    private GameObject _slotVisualsContainer;

    void Awake()
    {
        _slotOccupants = new GameObject[cols, rows]; // Initialize array once.
    }

    /// <summary>
    /// Populates the grid with new pentomino blocks in empty slots.
    /// This method is accessible from the Inspector context menu.
    /// </summary>
    [ContextMenu("Set Pentominoes")]
    public void Set()
    {
        if (pentominoFactory == null)
        {
            Debug.LogError("Pentomino Factory is not assigned in the PentominoSlot inspector. Please assign it.", this);
            return;
        }
        
        // Use the global scale from the GameConfig singleton.
        float currentGlobalScale = GameConfig.Instance != null ? GameConfig.Instance.globalScale : 1f;
        if (GameConfig.Instance == null)
        {
            Debug.LogWarning("GameConfig instance not found. Using default scale of 1.");
        }

        // Ensure the slot visuals container exists. If ClearSlots() was called, it might be null.
        if (_slotVisualsContainer == null)
        {
            _slotVisualsContainer = new GameObject("SlotVisuals");
            _slotVisualsContainer.transform.SetParent(this.transform);
        }
        
        // --- Calculate slot sprite scale factor ---
        float slotSpriteScaleFactor = 1f;
        if (slotSprite != null && slotSprite.bounds.size.x > 0)
        {
            slotSpriteScaleFactor = 1f / slotSprite.bounds.size.x;
        }
        float finalSlotSpriteSize = baseSpacing * currentGlobalScale;

        // Loop through each row and column.
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // If the slot is empty, generate a new pentomino for it.
                if (_slotOccupants[c, r] == null)
                {
                    // Calculate the world position for the slot.
                    Vector3 slotPosition = GetSlotWorldPosition(c, r);

                    // --- Create the visual for the slot itself ---
                    if (slotSprite != null)
                    {
                        GameObject slotVisual = new GameObject($"SlotVisual_{c}_{r}");
                        slotVisual.transform.SetParent(_slotVisualsContainer.transform);
                        slotVisual.transform.position = slotPosition;
                        slotVisual.transform.localScale = Vector3.one * finalSlotSpriteSize * slotSpriteScaleFactor;

                        SpriteRenderer sr = slotVisual.AddComponent<SpriteRenderer>();
                        sr.sprite = slotSprite;
                        sr.color = slotColor;
                        sr.sortingOrder = -1; // Draw behind the pentomino blocks.
                    }

                    // --- Use the factory to generate a new pentomino in the slot ---
                    // Pass this PentominoSlot instance and its grid coordinates to the factory.
                    GameObject newPentomino = pentominoFactory.GeneratePentomino(slotPosition, currentGlobalScale, this, c, r);
                    
                    if (newPentomino != null)
                    {
                        // Parent the new pentomino to this transform for a cleaner hierarchy.
                        newPentomino.transform.SetParent(this.transform);
                        // Mark the slot as occupied.
                        _slotOccupants[c, r] = newPentomino;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Marks a specific slot as empty. Called by Draggable when a pentomino leaves the slot.
    /// </summary>
    public void MarkSlotEmpty(int col, int row)
    {
        if (col >= 0 && col < cols && row >= 0 && row < rows)
        {
            _slotOccupants[col, row] = null;
        }
    }

    /// <summary>
    /// Marks a specific slot as occupied. Called by Draggable when a pentomino returns to the slot.
    /// </summary>
    public void OccupySlot(int col, int row, GameObject pentomino)
    {
        if (col >= 0 && col < cols && row >= 0 && row < rows)
        {
            _slotOccupants[col, row] = pentomino;
            pentomino.transform.SetParent(this.transform); // Ensure it's parented back correctly.
            pentomino.transform.position = GetSlotWorldPosition(col, row); // Snap to slot center.
        }
    }

    /// <summary>
    /// Calculates the world position for a given slot index.
    /// </summary>
    public Vector3 GetSlotWorldPosition(int col, int row)
    {
        // Use the global scale from the GameConfig singleton.
        float currentGlobalScale = GameConfig.Instance != null ? GameConfig.Instance.globalScale : 1f;
        
        float xPos = (col - (cols - 1) / 2f) * baseSpacing * currentGlobalScale;
        float yPos = (row - (rows - 1) / 2f) * baseSpacing * currentGlobalScale;
        return transform.position + new Vector3(xPos, yPos, 0);
    }

    /// <summary>
    /// Clears all pentominoes and slot visuals from the slots. This method is accessible from the Inspector context menu.
    /// </summary>
    [ContextMenu("Clear Slots")]
    public void ClearSlots()
    {
        // Destroy all pentominoes in slots.
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (_slotOccupants[c, r] != null)
                {
                    if (Application.isEditor && !Application.isPlaying) DestroyImmediate(_slotOccupants[c, r]);
                    else Destroy(_slotOccupants[c, r]);
                    _slotOccupants[c, r] = null;
                }
            }
        }

        // Destroy the slot visuals container.
        if (_slotVisualsContainer != null)
        {
            if (Application.isEditor && !Application.isPlaying) DestroyImmediate(_slotVisualsContainer);
            else Destroy(_slotVisualsContainer);
            _slotVisualsContainer = null; // Clear reference after destroying.
        }
    }
}
