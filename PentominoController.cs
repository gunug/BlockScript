using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Manages the generation and display of Pentomino blocks, acting as a factory.
/// A Pentomino is a plane geometric figure formed by joining five equal squares edge to edge.
/// This controller handles 63 fixed variations (including rotations and reflections).
/// </summary>
public class PentominoController : MonoBehaviour
{
    [Tooltip("Array of sprites to use for the blocks. A random sprite will be chosen for each new pentomino.")]
    public Sprite[] blockSprites;

    [Tooltip("The number of pixels to exclude from each side of the sprite for the collider.")]
    public float borderPixels = 0f;

    [Tooltip("The custom size for each block sprite. This affects only the visual size of the sprite, not the collider or block spacing.")]
    public Vector2 customBlockSize = Vector2.one;

    // A list to hold the definitions of all 63 unique pentomino shapes.
    private readonly List<Vector2Int[]> _allPentominoShapes = new List<Vector2Int[]>();

    // A list to keep track of the root GameObjects of the pentominoes managed by this controller (e.g., from DisplayRandomPentomino).
    private readonly List<GameObject> _managedPentominoRoots = new List<GameObject>();
    
    // The currently selected shape index
    private int _currentShapeIndex = -1;

    #region Unity Lifecycle Methods

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        InitializePentominoes();
    }

    /// <summary>
    /// Start is called before the first frame update.
    /// </summary>
    void Start()
    {
        if (blockSprites == null || blockSprites.Length == 0)
        {
            Debug.LogError("Block Sprites array is not assigned or empty in the PentominoController. Please assign sprites in the Inspector.");
            return;
        }

        // DisplayRandomPentomino(); // Removed as per user request. PentominoController no longer creates blocks automatically.
    }

    #endregion

    #region Public Methods
    
    // DisplayRandomPentomino() removed as it was not directly used in the new slot system and its simple purpose is now fulfilled by direct calls from PentominoSlot.

    /// <summary>
    /// Factory method to generate a new random pentomino at a specific position and scale.
    /// The created pentomino will have Draggable and CanvasGroup components.
    /// It can optionally be assigned a home slot.
    /// </summary>
    /// <param name="position">The world position to create the pentomino at.</param>
    /// <param name="globalScale">The overall scale for the new pentomino.</param>
    /// <param name="homeSlot">The PentominoSlot this pentomino belongs to (can be null).</param>
    /// <param name="col">The column index of the home slot.</param>
    /// <param name="row">The row index of the home slot.</param>
    /// <returns>The root GameObject of the newly created pentomino.</returns>
    public GameObject GeneratePentomino(Vector3 position, float globalScale, PentominoSlot homeSlot = null, int col = -1, int row = -1)
    {
        // 1. Create a root GameObject for the entire pentomino
        GameObject pentominoRoot = new GameObject("Pentomino");
        pentominoRoot.transform.position = position;
        pentominoRoot.transform.localScale = new Vector3(globalScale, globalScale, 1f);

        // Add components required for dragging and interaction.
        CanvasGroup canvasGroup = pentominoRoot.AddComponent<CanvasGroup>();
        Draggable draggable = pentominoRoot.AddComponent<Draggable>();
        if (homeSlot != null)
        {
            draggable.SetHomeSlot(homeSlot, col, row);
        }

        // 2. Select a random sprite for the new pentomino
        if (blockSprites == null || blockSprites.Length == 0)
        {
            Debug.LogError("Block Sprites array is not assigned or empty in the PentominoController.", this);
            Destroy(pentominoRoot);
            return null;
        }
        Sprite randomSprite = blockSprites[Random.Range(0, blockSprites.Length)];
        
        // --- Scale Factor Calculation ---
        float scaleFactor;
        float ppu = randomSprite.pixelsPerUnit;

        if (borderPixels > 0 && ppu > 0)
        {
            float contentWidthInPixels = randomSprite.rect.width - (borderPixels * 2);
            scaleFactor = contentWidthInPixels > 0 ? 1f / (contentWidthInPixels / ppu) : 1f / (randomSprite.rect.width / ppu);
        }
        else
        {
            scaleFactor = 1f / randomSprite.bounds.size.x;
        }

        // 3. Select a random pentomino shape
        int newShapeIndex = _currentShapeIndex;
        if (_allPentominoShapes.Count > 1) { while (newShapeIndex == _currentShapeIndex) { newShapeIndex = Random.Range(0, _allPentominoShapes.Count); } }
        else { newShapeIndex = 0; }
        _currentShapeIndex = newShapeIndex;
        Vector2Int[] shapePositions = _allPentominoShapes[_currentShapeIndex];

        // --- Calculate Centering Offset ---
        // Find the bounds of the shape to calculate its geometric center.
        float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
        foreach (var pos in shapePositions)
        {
            if (pos.x < minX) minX = pos.x;
            if (pos.x > maxX) maxX = pos.x;
            if (pos.y < minY) minY = pos.y;
            if (pos.y > maxY) maxY = pos.y;
        }
        // The center is halfway between the min and max bounds.
        float shapeCenterX = minX + (maxX - minX) / 2f;
        float shapeCenterY = minY + (maxY - minY) / 2f;
        
        // This offset will be added to each block piece to center the whole pentomino.
        Vector2 centeringOffset = new Vector2(-shapeCenterX, -shapeCenterY);

        // 4. Create the individual block pieces
        foreach (Vector2Int pos in shapePositions)
        {
            // Create a parent GameObject for the block piece (for collider and script)
            GameObject blockObject = new GameObject($"Block_{pos.x}_{pos.y}");
            blockObject.transform.SetParent(pentominoRoot.transform);
            blockObject.transform.localPosition = (Vector2)pos + centeringOffset; // Position relative to the pentomino root, with centering
            blockObject.transform.localScale = Vector3.one; // Local scale is 1, global scale is handled by the root

            // Add a child for the visual sprite
            GameObject spriteVisual = new GameObject("SpriteVisual");
            spriteVisual.transform.SetParent(blockObject.transform);
            spriteVisual.transform.localPosition = Vector3.zero;
            spriteVisual.transform.localScale = new Vector3(scaleFactor * customBlockSize.x, scaleFactor * customBlockSize.y, 1f);

            // Add and configure components
            SpriteRenderer sr = spriteVisual.AddComponent<SpriteRenderer>();
            sr.sprite = randomSprite;
            sr.sortingOrder = 1;

            BoxCollider2D collider = blockObject.AddComponent<BoxCollider2D>();
            if (borderPixels > 0 && ppu > 0)
            {
                float newWidth = (randomSprite.rect.width - (borderPixels * 2)) / ppu;
                float newHeight = (randomSprite.rect.height - (borderPixels * 2)) / ppu;
                collider.size = new Vector2(newWidth > 0 ? newWidth : 0, newHeight > 0 ? newHeight : 0);
            }

            blockObject.AddComponent<BlockPiece>();
        }

        return pentominoRoot;
    }

    #endregion
    
    #region Private Utility Methods
    
    /// <summary>
    /// Destroys all GameObjects that are actively managed by this controller.
    /// </summary>
    private void ClearManagedPentominoes()
    {
        foreach (GameObject block in _managedPentominoRoots)
        {
            if (block != null) Destroy(block);
        }
        _managedPentominoRoots.Clear();
    }

    #endregion

    #region Pentomino Shape Initialization

    /// <summary>
    /// Initializes the list of all 63 fixed pentomino shapes.
    /// It defines 12 base shapes and generates all unique rotations and reflections.
    /// </summary>
    private void InitializePentominoes()
    {
        // Define the 12 basic free pentominoes
        var baseShapes = new List<Vector2Int[]>
        {
            // I
            new[] { new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(0, 3), new Vector2Int(0, 4) },
            // L
            new[] { new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(0, 3), new Vector2Int(1, 0) },
            // P
            new[] { new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(2, 0) },
            // N
            new[] { new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(2, 0) },
            // F
            new[] { new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(2, 1) },
            // T
            new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(1, 1), new Vector2Int(1, 2) },
            // U
            new[] { new Vector2Int(0, 0), new Vector2Int(0, 2), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(1, 2) },
            // V
            new[] { new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(1, 2), new Vector2Int(2, 2) },
            // W
            new[] { new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(2, 2) },
            // X
            new[] { new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(2, 1) },
            // Y
            new[] { new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(1, 3) },
            // Z
            new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(2, 2) },
        };

        foreach (var shape in baseShapes)
        {
            AddShapeVariations(NormalizeShape(shape));
        }
    }

    /// <summary>
    /// Generates and adds all 8 orientations (4 rotations + 4 flipped rotations) for a given shape,
    /// if they are unique.
    /// </summary>
    private void AddShapeVariations(Vector2Int[] baseShape)
    {
        Vector2Int[] currentShape = baseShape;

        // Add 4 rotations
        for (int i = 0; i < 4; i++)
        {
            AddUniqueShape(currentShape);
            currentShape = RotateShape(currentShape);
        }

        // Add 4 rotations of the flipped shape
        currentShape = FlipShape(baseShape);
        for (int i = 0; i < 4; i++)
        {
            AddUniqueShape(currentShape);
            currentShape = RotateShape(currentShape);
        }
    }
    
    /// <summary>
    /// Adds a shape to the master list if it's not already present.
    /// </summary>
    private void AddUniqueShape(Vector2Int[] shape)
    {
        Vector2Int[] normalizedShape = NormalizeShape(shape);

        foreach (var existingShape in _allPentominoShapes)
        {
            if (AreShapesEqual(existingShape, normalizedShape))
            {
                return; // Shape already exists, do not add.
            }
        }
        _allPentominoShapes.Add(normalizedShape);
    }
    
    /// <summary>
    /// Checks if two shapes are identical.
    /// Assumes both shapes are normalized (sorted and translated to origin).
    /// </summary>
    private bool AreShapesEqual(Vector2Int[] shapeA, Vector2Int[] shapeB)
    {
        for (int i = 0; i < shapeA.Length; i++)
        {
            if (shapeA[i] != shapeB[i])
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Rotates a shape 90 degrees clockwise. (x, y) -> (y, -x)
    /// </summary>
    private Vector2Int[] RotateShape(Vector2Int[] shape)
    {
        Vector2Int[] newShape = new Vector2Int[shape.Length];
        for (int i = 0; i < shape.Length; i++)
        {
            newShape[i] = new Vector2Int(shape[i].y, -shape[i].x);
        }
        return NormalizeShape(newShape);
    }

    /// <summary>
    /// Flips a shape horizontally. (x, y) -> (-x, y)
    /// </summary>
    private Vector2Int[] FlipShape(Vector2Int[] shape)
    {
        Vector2Int[] newShape = new Vector2Int[shape.Length];
        for (int i = 0; i < shape.Length; i++)
        {
            newShape[i] = new Vector2Int(-shape[i].x, shape[i].y);
        }
        return NormalizeShape(newShape);
    }

    /// <summary>
    /// Normalizes a shape by translating it to the origin and sorting its points.
    /// This creates a canonical representation for easy comparison.
    /// </summary>
    private Vector2Int[] NormalizeShape(Vector2Int[] shape)
    {
        // Translate to origin
        int minX = shape.Min(p => p.x);
        int minY = shape.Min(p => p.y);
        Vector2Int[] translatedShape = shape.Select(p => new Vector2Int(p.x - minX, p.y - minY)).ToArray();

        // Sort points for consistent ordering
        return translatedShape.OrderBy(p => p.x).ThenBy(p => p.y).ToArray();
    }

    #endregion
}
