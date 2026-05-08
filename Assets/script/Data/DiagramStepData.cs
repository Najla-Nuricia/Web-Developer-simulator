using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Step: Merakit diagram arsitektur website.
/// Player harus menaruh potongan diagram ke posisi yang benar.
/// </summary>
[CreateAssetMenu(fileName = "DiagramStep_", menuName = "RepairGame/Steps/Diagram Step")]
public class DiagramStepData : RepairStepData
{
    [Header("Customer Problem")]
    [TextArea(3, 6)]
    [SerializeField] private string customerProblemDescription;
    [SerializeField] private string customerName = "Client";
    [SerializeField] private Sprite customerAvatar;
    
    [Header("Diagram Pieces")]
    [Tooltip("Sprite potongan diagram yang bisa didrag. Urutan di sini = urutan jawaban benar.")]
    [SerializeField] private List<DiagramPiece> diagramPieces = new List<DiagramPiece>();
    
    [Header("Answer Configuration")]
    [Tooltip("Jumlah slot/pilihan yang tersedia (bisa lebih dari jumlah pieces untuk distractor).")]
    [SerializeField] private int totalSlotCount = 6;
    
    [Tooltip("Apakah urutan penting? Jika true, piece harus di slot dengan index yang benar.")]
    [SerializeField] private bool requireExactPosition = true;
    
    [Tooltip("Apakah piece yang salah bisa didrop di slot?")]
    [SerializeField] private bool allowWrongDrop = true;
    
    // Properties
    public string CustomerProblemDescription => customerProblemDescription;
    public string CustomerName => customerName;
    public Sprite CustomerAvatar => customerAvatar;
    public IReadOnlyList<DiagramPiece> DiagramPieces => diagramPieces;
    public int TotalSlotCount => totalSlotCount;
    public bool RequireExactPosition => requireExactPosition;
    public bool AllowWrongDrop => allowWrongDrop;
    
    /// <summary>
    /// Mengembalikan jumlah piece yang benar-benar harus dipasang.
    /// </summary>
    public int RequiredPieceCount => diagramPieces.Count;
    
    /// <summary>
    /// Mengembalikan jawaban yang benar untuk slot tertentu.
    /// Returns -1 jika slot kosong (tidak ada jawaban yang benar di sana).
    /// </summary>
    public int GetCorrectPieceIndexForSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= diagramPieces.Count) return -1;
        return diagramPieces[slotIndex].correctSlotIndex;
    }
    
    public override IRepairValidator CreateValidator()
    {
        return new DiagramValidator();
    }
    
    public override string GetStepType() => "Diagram Assembly";
    
    /// <summary>
    /// Validasi cepat: cek apakah semua piece sudah di slot yang benar.
    /// </summary>
    public bool IsCorrectPlacement(List<int> pieceToSlotMapping)
    {
        if (pieceToSlotMapping.Count != diagramPieces.Count) return false;
        
        for (int i = 0; i < diagramPieces.Count; i++)
        {
            if (pieceToSlotMapping[i] != diagramPieces[i].correctSlotIndex)
                return false;
        }
        return true;
    }
}

/// <summary>
/// Data untuk satu potongan diagram.
/// </summary>
[System.Serializable]
public class DiagramPiece
{
    [Tooltip("ID unik piece ini")]
    public int pieceId;
    
    [Tooltip("Sprite yang ditampilkan pada draggable item")]
    public Sprite pieceSprite;
    
    [Tooltip("Index slot yang benar untuk piece ini")]
    public int correctSlotIndex;
    
    [Tooltip("Nama piece untuk UI")]
    public string pieceName;
    
    [Tooltip("Deskripsi piece (opsional, untuk hint)")]
    [TextArea(2, 4)]
    public string pieceDescription;
    
    [Tooltip("Ukuran piece di UI")]
    public Vector2 pieceSize = new Vector2(100, 100);
}