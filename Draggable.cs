using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Allows a GameObject to be dragged and dropped, with logic for snapping to a GridMaker grid.
/// Requires a CanvasGroup component on the same GameObject.
/// Requires a Physics 2D Raycaster on the main camera and an EventSystem in the scene.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private GridMaker _grid;
    private CanvasGroup _canvasGroup;
    private float _initialScale;

    // Home slot information
    private PentominoSlot _homeSlot;
    private Vector2Int _homeSlotIndex;
    private Vector3 _homeSlotWorldPosition;

    // The list of grid coordinates this draggable currently occupies (if on grid).
    private readonly List<Vector2Int> _occupiedCells = new List<Vector2Int>();

    void Awake()
    {
        _grid = FindObjectOfType<GridMaker>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _initialScale = transform.localScale.x;
    }

    /// <summary>
    /// Called by PentominoSlot to set this draggable's home slot.
    /// </summary>
    public void SetHomeSlot(PentominoSlot slot, int col, int row)
    {
        _homeSlot = slot;
        _homeSlotIndex = new Vector2Int(col, row);
        _homeSlotWorldPosition = _homeSlot.GetSlotWorldPosition(col, row);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = false; // Allow raycasts to pass through to the grid.

        // Visually "lift" the piece.
        transform.localScale = Vector3.one * _initialScale * 1.1f;

        // If this pentomino was on the main grid, vacate its cells.
        foreach (var cellCoord in _occupiedCells)
        {
            _grid.VacateCell(cellCoord.x, cellCoord.y);
        }
        _occupiedCells.Clear();

        // If it came from a slot, mark that slot as empty.
        if (_homeSlot != null)
        {
            _homeSlot.MarkSlotEmpty(_homeSlotIndex.x, _homeSlotIndex.y);
        }

        // Parent to the root of the scene temporarily, so it's not affected by parent's movement.
        transform.SetParent(null);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 screenPoint = Input.mousePosition;
        screenPoint.z = 10.0f; // Distance from the camera. Adjust if necessary.
        transform.position = Camera.main.ScreenToWorldPoint(screenPoint);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Restore visual state.
        transform.localScale = Vector3.one * _initialScale;
        _canvasGroup.blocksRaycasts = true;

        if (TrySnapToGrid())
        {
            // If snapped to grid, reparent to the grid and clear home slot info.
            transform.SetParent(_grid.transform);
            _homeSlot = null; // No longer belongs to a slot.
        }
        else
        {
            // If snapping fails, return to the original slot position.
            transform.position = _homeSlotWorldPosition;
            if (_homeSlot != null)
            {
                _homeSlot.OccupySlot(_homeSlotIndex.x, _homeSlotIndex.y, this.gameObject);
            }
            // Re-parent back to the slot container.
            if (_homeSlot != null)
            {
                 transform.SetParent(_homeSlot.transform);
            }
            else // If no home slot (e.g. from a palette), destroy it if it cannot snap.
            {
                Destroy(gameObject);
            }
        }
    }

    private bool TrySnapToGrid()
    {
        if (_grid == null) return false;

        var childPieces = GetComponentsInChildren<BlockPiece>();
        // Ensure there are child pieces to prevent errors with empty draggable objects.
        if (childPieces.Length == 0) return false;

        var targetGridCoords = new List<Vector2Int>();
        
        // Calculate the proposed root position if the first piece snaps to its nearest grid cell.
        Vector2Int anchorGridPos = _grid.WorldToGrid(childPieces[0].transform.position);
        Vector3 snappedRootPosition = _grid.GridToWorld(anchorGridPos.x, anchorGridPos.y) - (childPieces[0].transform.localPosition * _grid._currentScale);

        transform.position = snappedRootPosition;


        // 3. Occupy the new cells.
        foreach (var coord in targetGridCoords)
        {
            _grid.OccupyCell(coord.x, coord.y, transform); // Store the root transform.
            _occupiedCells.Add(coord);
        }

        return true;
    }
}
