using UnityEngine;

/// <summary>
/// CONTOH: Step baru untuk mengedit file .env.
/// Player harus mengisi value yang benar untuk setiap key.
/// </summary>
[CreateAssetMenu(fileName = "EnvEditorStep_", menuName = "RepairGame/Steps/Env Editor Step")]
public class EnvEditorStepData : RepairStepData
{
    [Header("Env Configuration")]
    [SerializeField] private string fileName = ".env";
    [TextArea(3, 6)]
    [SerializeField] private string fileDescription;
    
    [Header("Env Variables")]
    [SerializeField] private EnvVariable[] envVariables;
    
    [Header("Distractors")]
    [SerializeField] private string[] wrongValues;  // Value salah untuk pilihan
    
    public string FileName => fileName;
    public string FileDescription => fileDescription;
    public EnvVariable[] EnvVariables => envVariables;
    
    public override IRepairValidator CreateValidator()
    {
        return new EnvEditorValidator();
    }
    
    public override string GetStepType() => "Environment Editor";
}

[System.Serializable]
public class EnvVariable
{
    public string key;
    [TextArea(1, 3)]
    public string description;
    public string correctValue;
    public bool isSecret;           // Jika true, tampilkan sebagai password field
}

/// <summary>
/// Validator untuk Env Editor.
/// </summary>
public class EnvEditorValidator : IRepairValidator
{
    private string lastFeedback = "";
    
    public bool Validate(object playerInput, RepairStepData stepData)
    {
        if (playerInput is not System.Collections.Generic.Dictionary<string, string> inputs)
            return false;
            
        if (stepData is not EnvEditorStepData envData)
            return false;
            
        foreach (var variable in envData.EnvVariables)
        {
            if (!inputs.ContainsKey(variable.key) || inputs[variable.key] != variable.correctValue)
            {
                lastFeedback = $"Value untuk '{variable.key}' salah!";
                return false;
            }
        }
        
        lastFeedback = "File .env berhasil dikonfigurasi!";
        return true;
    }
    
    public string GetFeedbackMessage() => lastFeedback;
}