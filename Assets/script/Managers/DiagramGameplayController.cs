using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Controller khusus untuk Diagram Step.
/// Mengatur spawn piece, slot, dan validasi.
/// </summary>
public class DiagramGameplayController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform pieceSpawnArea;      // Area spawn draggable pieces
    [SerializeField] private Transform slotArea;            // Area slot di diagram
    [SerializeField] private GameObject draggablePiecePrefab;
    [SerializeField] private GameObject slotPrefab;
    
    [Header("Layout")]
    [SerializeField] private Vector2 pieceSpacing = new Vector2(120, 0);
    [SerializeField] private Vector2 slotSpacing = new Vector2(120, 0);
    [SerializeField] private int slotsPerRow = 3;
    
    // State
    private DiagramStepData currentData;
    private List<DraggableItem> spawnedPieces = new List<DraggableItem>();
    private List<SnapSlot> spawnedSlots = new List<SnapSlot>();
    private Dictionary<int, int> pieceToSlotMapping = new Dictionary<int, int>();
    
    // Events
    public System.Action OnAllPiecesPlaced;
    
    /// <summary>
    /// Initialize controller dengan data step.
    /// </summary>
    public void Initialize(DiagramStepData data)
    {
        currentData = data;
        ClearBoard();
        SpawnSlots();
        SpawnPieces();
        UpdateCustomerUI();
    }
    
    private void ClearBoard()
    {
        // Hapus piece dan slot yang lama
        foreach (var piece in spawnedPieces)
        {
            if (piece != null) Destroy(piece.gameObject);
        }
        spawnedPieces.Clear();
        
        foreach (var slot in spawnedSlots)
        {
            if (slot != null) Destroy(slot.gameObject);
        }
        spawnedSlots.Clear();
        
        pieceToSlotMapping.Clear();
    }
    
    private void SpawnSlots()
    {
        int totalSlots = currentData.TotalSlotCount;
        
        for (int i = 0; i < totalSlots; i++)
        {
            var slotObj = Instantiate(slotPrefab, slotArea);
            var slot = slotObj.GetComponent<SnapSlot>();
            
            // Hitung posisi grid
            int row = i / slotsPerRow;
            int col = i % slotsPerRow;
            Vector2 pos = new Vector2(col * slotSpacing.x, -row * slotSpacing.y);
            
            (slotObj.transform as RectTransform).anchoredPosition = pos;
            
            // Setup slot
            slot.Setup(i);
            slot.OnPiecePlaced += OnPiecePlacedInSlot;
            slot.OnPieceRemoved += OnPieceRemovedFromSlot;
            
            spawnedSlots.Add(slot);
        }
    }
    
    private void SpawnPieces()
    {
        var pieces = currentData.DiagramPieces;
        
        for (int i = 0; i < pieces.Count; i++)
        {
            var pieceData = pieces[i];
            
            var pieceObj = Instantiate(draggablePiecePrefab, pieceSpawnArea);
            var draggable = pieceObj.GetComponent<DraggableItem>();
            
            // Setup posisi
            Vector2 pos = new Vector2(i * pieceSpacing.x, 0);
            (pieceObj.transform as RectTransform).anchoredPosition = pos;
            
            // Initialize
            draggable.Initialize(i, pieceData.pieceId, pieceData.pieceSprite);
            draggable.SetOriginalPosition(pos);
            
            // Subscribe events
            draggable.OnDroppedOnSlot += OnPieceDropped;
            draggable.OnReturnedToOrigin += OnPieceReturned;
            
            // Set ukuran
            var rect = pieceObj.GetComponent<RectTransform>();
            rect.sizeDelta = pieceData.pieceSize;
            
            spawnedPieces.Add(draggable);
        }
        
        // Acak urutan piece (opsional, untuk variasi)
        ShufflePieces();
    }
    
    private void ShufflePieces()
    {
        // Fisher-Yates shuffle untuk posisi piece
        for (int i = spawnedPieces.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            
            // Swap posisi
            var temp = spawnedPieces[i].GetComponent<RectTransform>().anchoredPosition;
            spawnedPieces[i].GetComponent<RectTransform>().anchoredPosition = 
                spawnedPieces[j].GetComponent<RectTransform>().anchoredPosition;
            spawnedPieces[j].GetComponent<RectTransform>().anchoredPosition = temp;
            
            // Update original position
            spawnedPieces[i].SetOriginalPosition(spawnedPieces[i].GetComponent<RectTransform>().anchoredPosition);
            spawnedPieces[j].SetOriginalPosition(spawnedPieces[j].GetComponent<RectTransform>().anchoredPosition);
        }
    }
    
    private void UpdateCustomerUI()
    {
        // Update UI customer problem
        var uiManager = FindObjectOfType<UIManager>();
        uiManager?.ShowCustomerProblem(
            currentData.CustomerName,
            currentData.CustomerProblemDescription,
            currentData.CustomerAvatar
        );
    }
    
    private void OnPieceDropped(DraggableItem piece, SnapSlot slot)
    {
        pieceToSlotMapping[piece.PieceIndex] = slot.SlotIndex;
        
        // Cek apakah semua piece sudah terpasang
        if (pieceToSlotMapping.Count == currentData.RequiredPieceCount)
        {
            OnAllPiecesPlaced?.Invoke();
            ValidatePlacement();
        }
    }
    
    private void OnPieceReturned(DraggableItem piece)
    {
        if (pieceToSlotMapping.ContainsKey(piece.PieceIndex))
        {
            pieceToSlotMapping.Remove(piece.PieceIndex);
        }
    }
    
    private void OnPiecePlacedInSlot(SnapSlot slot, DraggableItem piece) { }
    private void OnPieceRemovedFromSlot(SnapSlot slot) { }
    
    /// <summary>
    /// Validasi placement saat ini.
    /// </summary>
    public void ValidatePlacement()
    {
        // Build list placement untuk validator
        var placements = new List<SlotPlacement>();
        
        for (int i = 0; i < currentData.DiagramPieces.Count; i++)
        {
            var placement = new SlotPlacement
            {
                PieceIndex = i,
                CurrentSlotIndex = pieceToSlotMapping.ContainsKey(i) ? pieceToSlotMapping[i] : -1
            };
            placements.Add(placement);
        }
        
        // Validasi menggunakan validator dari ScriptableObject
        bool isCorrect = currentData.ValidateInput(placements);
        
        // Submit ke LevelManager
        LevelManager.Instance?.SubmitStepResult(isCorrect, placements);
    }
    
    /// <summary>
    /// Force validate (untuk tombol submit manual).
    /// </summary>
    public void ForceValidate()
    {
        if (pieceToSlotMapping.Count == currentData.RequiredPieceCount)
        {
            ValidatePlacement();
        }
    }
    
    /// <summary>
    /// Hint: Highlight slot yang benar untuk piece yang belum terpasang.
    /// </summary>
    public void ShowHint()
    {
        foreach (var piece in spawnedPieces)
        {
            if (piece.IsPlaced) continue;
            
            int correctSlot = currentData.DiagramPieces[piece.PieceIndex].correctSlotIndex;
            if (correctSlot >= 0 && correctSlot < spawnedSlots.Count)
            {
                spawnedSlots[correctSlot].SetHighlight(true, true);
                
                // Remove highlight after delay
                Invoke(nameof(ClearHighlights), 2f);
            }
        }
    }
    
    private void ClearHighlights()
    {
        foreach (var slot in spawnedSlots)
        {
            slot.SetHighlight(false);
        }
    }
}