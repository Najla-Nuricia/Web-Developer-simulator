using UnityEngine;
using UnityEngine.EventSystems;
using System;

/// <summary>
/// Komponen untuk item yang bisa didrag.
/// Attach ke setiap potongan diagram.
/// </summary>
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Draggable Settings")]
    [SerializeField] private int pieceIndex;           // Index piece ini dalam DiagramStepData
    [SerializeField] private int pieceId;              // ID unik piece
    
    [Header("Visual")]
    [SerializeField] private bool useScaleEffect = true;
    [SerializeField] private float dragScale = 1.1f;
    [SerializeField] private float returnDuration = 0.3f;
    
    // Events
    public event Action<DraggableItem> OnDragStarted;
    public event Action<DraggableItem, SnapSlot> OnDroppedOnSlot;
    public event Action<DraggableItem> OnReturnedToOrigin;
    
    // Internal
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas parentCanvas;
    private Vector3 originalPosition;
    private Transform originalParent;
    private SnapSlot currentSlot;
    private bool isDragging = false;
    private bool isPlaced = false;
    
    // Properties
    public int PieceIndex => pieceIndex;
    public int PieceId => pieceId;
    public bool IsPlaced => isPlaced;
    public SnapSlot CurrentSlot => currentSlot;
    
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();
        
        // Simpan posisi awal
        originalPosition = rectTransform.anchoredPosition;
        originalParent = transform.parent;
    }
    
    public void Initialize(int index, int id, Sprite sprite)
    {
        pieceIndex = index;
        pieceId = id;
        
        var image = GetComponent<UnityEngine.UI.Image>();
        if (image != null && sprite != null)
            image.sprite = sprite;
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isPlaced && currentSlot != null)
        {
            // Lepas dari slot saat ini
            currentSlot.ReleasePiece();
            currentSlot = null;
            isPlaced = false;
        }
        
        isDragging = true;
        canvasGroup.alpha = 0.8f;
        canvasGroup.blocksRaycasts = false;  // Agar raycast bisa ke slot di bawahnya
        
        if (useScaleEffect)
            rectTransform.localScale = Vector3.one * dragScale;
        
        // Bring to front
        transform.SetAsLastSibling();
        
        OnDragStarted?.Invoke(this);
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        
        // Move dengan mouse/touch
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentCanvas.transform as RectTransform,
            eventData.position,
            parentCanvas.worldCamera,
            out Vector2 localPoint
        );
        
        rectTransform.anchoredPosition = localPoint;
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        
        if (useScaleEffect)
            rectTransform.localScale = Vector3.one;
        
        // Cek apakah drop di slot yang valid
        SnapSlot targetSlot = null;
        
        // Raycast untuk mencari slot di bawah pointer
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        
        foreach (var result in results)
        {
            var slot = result.gameObject.GetComponent<SnapSlot>();
            if (slot != null && slot.CanAcceptPiece(this))
            {
                targetSlot = slot;
                break;
            }
        }
        
        if (targetSlot != null)
        {
            // Snap ke slot
            SnapToSlot(targetSlot);
        }
        else
        {
            // Return ke posisi awal
            ReturnToOrigin();
        }
    }
    
    /// <summary>
    /// Snap piece ke slot tertentu.
    /// </summary>
    public void SnapToSlot(SnapSlot slot)
    {
        currentSlot = slot;
        isPlaced = true;
        
        // Parent ke slot
        transform.SetParent(slot.transform);
        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.localScale = Vector3.one;
        
        slot.PlacePiece(this);
        
        OnDroppedOnSlot?.Invoke(this, slot);
    }
    
    /// <summary>
    /// Return ke posisi awal dengan animasi.
    /// </summary>
    public void ReturnToOrigin()
    {
        currentSlot = null;
        isPlaced = false;
        
        // Return ke parent asli
        transform.SetParent(originalParent);
        
        // Animasi return (bisa diganti dengan DOTween/LeanTween)
        StartCoroutine(ReturnToOriginCoroutine());
        
        OnReturnedToOrigin?.Invoke(this);
    }
    
    private System.Collections.IEnumerator ReturnToOriginCoroutine()
    {
        Vector2 startPos = rectTransform.anchoredPosition;
        float elapsed = 0f;
        
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / returnDuration;
            // Ease out quad
            t = 1 - (1 - t) * (1 - t);
            
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, originalPosition, t);
            yield return null;
        }
        
        rectTransform.anchoredPosition = originalPosition;
    }
    
    /// <summary>
    /// Force return tanpa animasi.
    /// </summary>
    public void ForceReturnToOrigin()
    {
        StopAllCoroutines();
        transform.SetParent(originalParent);
        rectTransform.anchoredPosition = originalPosition;
        currentSlot = null;
        isPlaced = false;
    }
    
    /// <summary>
    /// Set posisi origin baru (untuk reset level).
    /// </summary>
    public void SetOriginalPosition(Vector2 newPos)
    {
        originalPosition = newPos;
    }
    
    /// <summary>
    /// Reset ke keadaan awal.
    /// </summary>
    public void ResetItem()
    {
        ForceReturnToOrigin();
    }
}