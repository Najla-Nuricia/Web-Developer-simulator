using System.Collections.Generic;

/// <summary>
/// Validator khusus untuk Diagram Step.
/// Membandingkan mapping piece-to-slot dengan jawaban di ScriptableObject.
/// </summary>
public class DiagramValidator : IRepairValidator
{
    private string lastFeedback = "";
    
    public bool Validate(object playerInput, RepairStepData stepData)
    {
        if (stepData is not DiagramStepData diagramData)
        {
            lastFeedback = "Invalid step data type!";
            return false;
        }
        
        if (playerInput is not List<SlotPlacement> placements)
        {
            lastFeedback = "Invalid input format!";
            return false;
        }
        
        // Validasi: semua piece yang required sudah dipasang?
        int placedCount = 0;
        foreach (var placement in placements)
        {
            if (placement.IsPlaced) placedCount++;
        }
        
        if (placedCount < diagramData.RequiredPieceCount)
        {
            lastFeedback = $"Belum semua komponen terpasang! ({placedCount}/{diagramData.RequiredPieceCount})";
            return false;
        }
        
        // Validasi: cek setiap piece apakah di slot yang benar
        for (int i = 0; i < placements.Count; i++)
        {
            var placement = placements[i];
            if (!placement.IsPlaced) continue;
            
            int correctSlot = diagramData.DiagramPieces[i].correctSlotIndex;
            
            if (diagramData.RequireExactPosition && placement.CurrentSlotIndex != correctSlot)
            {
                lastFeedback = $"Komponen '{diagramData.DiagramPieces[i].pieceName}' berada di posisi salah!";
                return false;
            }
        }
        
        lastFeedback = "Semua komponen terpasang dengan benar! Website berhasil diperbaiki!";
        return true;
    }
    
    public string GetFeedbackMessage() => lastFeedback;
}

/// <summary>
/// Data placement satu piece di slot.
/// </summary>
public class SlotPlacement
{
    public int PieceIndex { get; set; }
    public int CurrentSlotIndex { get; set; } = -1;
    public bool IsPlaced => CurrentSlotIndex >= 0;
}