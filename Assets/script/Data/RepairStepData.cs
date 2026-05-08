using UnityEngine;

/// <summary>
/// Abstract base class untuk semua jenis step perbaikan.
/// Gunakan Polymorphism untuk menambah tipe step baru.
/// </summary>
public abstract class RepairStepData : ScriptableObject
{
    [Header("Step Info")]
    [SerializeField] private string stepId;
    [SerializeField] private string stepName;
    [TextArea(3, 6)]
    [SerializeField] private string stepDescription;
    [SerializeField] private Sprite stepIcon;
    
    [Header("Step Settings")]
    [SerializeField] private float timeLimit = 60f;           // 0 = unlimited
    [SerializeField] private int maxAttempts = 3;
    [SerializeField] private int scoreReward = 100;
    
    // Properties
    public string StepId => stepId;
    public string StepName => stepName;
    public string StepDescription => stepDescription;
    public Sprite StepIcon => stepIcon;
    public float TimeLimit => timeLimit;
    public int MaxAttempts => maxAttempts;
    public int ScoreReward => scoreReward;
    
    /// <summary>
    /// Factory method untuk membuat validator spesifik untuk tipe step ini.
    /// Polymorphism: Setiap turunan mengembalikan validator yang sesuai.
    /// </summary>
    public abstract IRepairValidator CreateValidator();
    
    /// <summary>
    /// Mengembalikan tipe step untuk UI dan logging.
    /// </summary>
    public abstract string GetStepType();
    
    // Validation helper
    public virtual bool ValidateInput(object playerInput)
    {
        var validator = CreateValidator();
        return validator.Validate(playerInput, this);
    }
}