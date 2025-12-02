using UnityEngine;

/// <summary>
/// Creates a visual grid and also manages the logical state of the grid,
/// such as which cells are occupied.
/// </summary>
public class GridMaker : MonoBehaviour
{
    [Header("Grid Dimensions")]
    [Tooltip("The number of rows in the grid.")]
    public int rows = 9;
    [Tooltip("The number of columns in the grid.")]
    public int cols = 9;

    [Header("Visuals")]
    [Tooltip("The sprite to use for each cell in the grid.")]
    public Sprite gridSprite;
    [Tooltip("The visual size of the grid sprites. This does not affect grid spacing.")]
    public Vector2 spriteSize = Vector2.one;

    // Logical grid to keep track of what occupies each cell.
    private Transform[,] _gridOccupation;
    private float _currentScale = 1f;

    #region Unity Lifecycle
    void Awake()
    {
        // Initialize the logical grid.
        _gridOccupation = new Transform[cols, rows];
        
        // Get scale from config.
        _currentScale = GameConfig.Instance != null ? GameConfig.Instance.globalScale : 1f;
        if (GameConfig.Instance == null)
        {
            Debug.LogWarning("GameConfig instance not found. Using default scale of 1.");
        }
    }

    void Start()
    {
        GenerateVisualGrid();
    }
    #endregion

    #region Public Grid State Methods

    /// <summary>
    /// Gets the world position of the center of a grid cell.
    /// </summary>
    /// <param name="x">Grid x-coordinate.</param>
    /// <param name="y">Grid y-coordinate.</param>
    /// <returns>The world position of the cell's center.</returns>
    public Vector3 GridToWorld(int x, int y)
    {
        Vector3 localPos = new Vector3(x, y, 0) * _currentScale;
        return transform.position + localPos;
    }
    
    /// <summary>
    /// Converts a world position to the nearest grid coordinate.
    /// </summary>
    /// <param name="worldPosition">The world position to convert.</param>
    /// <returns>The (x, y) coordinate in the grid.</returns>
    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        // Adjust for the GridMaker's own position and scale.
        Vector3 localPos = (worldPosition - transform.position) / _currentScale;
        
        // Round to the nearest integer to get the grid coordinate.
        return new Vector2Int(Mathf.RoundToInt(localPos.x), Mathf.RoundToInt(localPos.y));
    }

    /// <summary>
    /// Checks if a grid coordinate is within the defined bounds of the grid.
    /// </summary>
    public bool IsValidGridPos(int x, int y)
    {
        return x >= 0 && x < cols && y >= 0 && y < rows;
    }

    /// <summary>
    /// Checks if a specific cell is already occupied by another block.
    /// </summary>
    public bool IsCellOccupied(int x, int y)
    {
        return IsValidGridPos(x, y) && _gridOccupation[x, y] != null;
    }

    /// <summary>
    /// Marks a cell as occupied by a specific block piece's transform.
    /// </summary>
    public void OccupyCell(int x, int y, Transform blockTransform)
    {
        if (IsValidGridPos(x, y))
        {
            _gridOccupation[x, y] = blockTransform;
        }
    }

    /// <summary>
    /// Marks a cell as vacant.
    /// </summary>
    public void VacateCell(int x, int y)
    {
        if (IsValidGridPos(x, y))
        {
            _gridOccupation[x, y] = null;
        }
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Generates and displays the visual grid based on the public properties.
    /// </summary>
    private void GenerateVisualGrid()
    {
        if (gridSprite == null)
        {
            Debug.LogError("Grid Sprite is not assigned in the GridMaker. Please assign a sprite in the Inspector.");
            return;
        }

        // --- Scale Factor Calculation ---
        float scaleFactor = 1f;
        if (gridSprite.bounds.size.x > 0)
        {
            scaleFactor = 1f / gridSprite.bounds.size.x;
        }

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // Create a parent GameObject for the grid cell.
                GameObject cell = new GameObject($"GridCell_{c}_{r}");
                cell.transform.SetParent(transform);
                cell.transform.localPosition = new Vector3(c, r, 0) * _currentScale;
                cell.transform.localScale = new Vector3(_currentScale, _currentScale, 1f);

                // Create a child GameObject for the visual sprite.
                GameObject spriteVisual = new GameObject("SpriteVisual");
                spriteVisual.transform.SetParent(cell.transform);
                spriteVisual.transform.localPosition = Vector3.zero;
                
                // Apply the base scale factor and the custom visual size.
                spriteVisual.transform.localScale = new Vector3(scaleFactor * spriteSize.x, scaleFactor * spriteSize.y, 1f);

                // Add and configure the SpriteRenderer.
                SpriteRenderer sr = spriteVisual.AddComponent<SpriteRenderer>();
                sr.sprite = gridSprite;
                sr.sortingOrder = 0; // Place grid sprites behind other elements.
            }
        }
    }
    #endregion
}
