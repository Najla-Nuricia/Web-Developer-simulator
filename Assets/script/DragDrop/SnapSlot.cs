using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Slot tempat draggable piece bisa di-snap.
/// Attach ke setiap slot di UI.
/// </summary>
public class SnapSlot : MonoBehaviour
{
    [Header("Slot Configuration")]
    [SerializeField] private int slotIndex;            // Index unik slot ini
    [SerializeField] private bool acceptAnyPiece;      // Jika true, semua piece bisa masuk
    [SerializeField] private int acceptedPieceId = -1; // Jika spesifik, hanya piece ini yang bisa masuk (-1 = any)
    
    [Header("Visual")]
    [SerializeField] private Image slotImage;
    [SerializeField] private Color emptyColor = new Color(1, 1, 1, 0.3f);
    [SerializeField] private Color occupiedColor = new Color(1, 1, 1, 0.8f);
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private Color wrongColor = Color.red;
    
    [Header("Optional")]
    [SerializeField] private Sprite slotPlaceholder;   // Gambar placeholder di slot kosong
    
    // State
    private DraggableItem placedPiece;
    private bool isOccupied = false;
    
    // Events
    public System.Action<SnapSlot, DraggableItem> OnPiecePlaced;
    public System.Action<SnapSlot> OnPieceRemoved;
    
    // Properties
    public int SlotIndex => slotIndex;
    public bool IsOccupied => isOccupied;
    public DraggableItem PlacedPiece => placedPiece;
    
    private void Awake()
    {
        if (slotImage == null)
            slotImage = GetComponent<Image>();
        
        UpdateVisual();
    }
    
    /// <summary>
    /// Cek apakah slot bisa menerima piece ini.
    /// </summary>
    public bool CanAcceptPiece(DraggableItem piece)
    {
        if (isOccupied) return false;
        
        if (acceptAnyPiece) return true;
        
        // Cek apakah piece ID cocok
        if (acceptedPieceId >= 0 && piece.PieceId != acceptedPieceId)
            return false;
        
        return true;
    }
    
    /// <summary>
    /// Place piece ke slot ini.
    /// </summary>
    public void PlacePiece(DraggableItem piece)
    {
        placedPiece = piece;
        isOccupied = true;
        UpdateVisual();
        
        OnPiecePlaced?.Invoke(this, piece);
    }
    
    /// <summary>
    /// Lepas piece dari slot.
    /// </summary>
    public void ReleasePiece()
    {
        placedPiece = null;
        isOccupied = false;
        UpdateVisual();
        
        OnPieceRemoved?.Invoke(this);
    }
    
    /// <summary>
    /// Highlight slot (misalnya saat drag hover).
    /// </summary>
    public void SetHighlight(bool highlight, bool isValid = true)
    {
        if (slotImage == null) return;
        
        if (highlight)
        {
            slotImage.color = isValid ? highlightColor : wrongColor;
        }
        else
        {
            UpdateVisual();
        }
    }
    
    private void UpdateVisual()
    {
        if (slotImage == null) return;
        
        slotImage.color = isOccupied ? occupiedColor : emptyColor;
        
        // Update placeholder
        if (!isOccupied && slotPlaceholder != null)
        {
            slotImage.sprite = slotPlaceholder;
        }
    }
    
    /// <summary>
    /// Setup slot dari data.
    /// </summary>
    public void Setup(int index, int? requiredPieceId = null)
    {
        slotIndex = index;
        if (requiredPieceId.HasValue)
        {
            acceptedPieceId = requiredPieceId.Value;
            acceptAnyPiece = false;
        }
        else
        {
            acceptAnyPiece = true;
        }
    }
    
    /// <summary>
    /// Reset slot ke keadaan kosong.
    /// </summary>
    public void ResetSlot()
    {
        if (placedPiece != null)
        {
            placedPiece.ForceReturnToOrigin();
        }
        ReleasePiece();
    }
}