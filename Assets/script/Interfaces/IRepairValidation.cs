/// <summary>
/// Interface untuk semua validator step.
/// Polymorphism: Setiap tipe step punya cara validasi berbeda.
/// </summary>
public interface IRepairValidator
{
    /// <summary>
    /// Validasi input player terhadap data step.
    /// </summary>
    /// <param name="playerInput">Input dari player (bisa List, string, bool, dll)</param>
    /// <param name="stepData">Data step yang sedang dimainkan</param>
    /// <returns>True jika valid/benar</returns>
    bool Validate(object playerInput, RepairStepData stepData);
    
    /// <summary>
    /// Mendapatkan pesan feedback untuk player.
    /// </summary>
    string GetFeedbackMessage();
}