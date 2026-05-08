using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Menampung semua step dalam satu level.
/// Level bisa memiliki banyak tahap perbaikan berbeda.
/// </summary>
[CreateAssetMenu(fileName = "Level_", menuName = "RepairGame/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Level Info")]
    [SerializeField] private string levelId;
    [SerializeField] private string levelName;
    [TextArea(2, 4)]
    [SerializeField] private string levelDescription;
    [SerializeField] private Sprite levelThumbnail;
    [SerializeField] private int levelNumber = 1;
    
    [Header("Level Settings")]
    [SerializeField] private int targetScore = 300;
    [SerializeField] private float totalTimeLimit = 300f;        // 0 = unlimited
    [SerializeField] private int maxLives = 3;
    
    [Header("Step Sequence")]
    [Tooltip("Urutan step yang harus diselesaikan. Bisa mix tipe step berbeda!")]
    [SerializeField] private List<RepairStepData> steps = new List<RepairStepData>();
    
    [Header("Rewards")]
    [SerializeField] private int starThreshold1 = 100;
    [SerializeField] private int starThreshold2 = 200;
    [SerializeField] private int starThreshold3 = 300;
    
    // Properties
    public string LevelId => levelId;
    public string LevelName => levelName;
    public string LevelDescription => levelDescription;
    public Sprite LevelThumbnail => levelThumbnail;
    public int LevelNumber => levelNumber;
    public int TargetScore => targetScore;
    public float TotalTimeLimit => totalTimeLimit;
    public int MaxLives => maxLives;
    public IReadOnlyList<RepairStepData> Steps => steps;
    
    public int StepCount => steps.Count;
    
    /// <summary>
    /// Mendapatkan step pada index tertentu.
    /// </summary>
    public RepairStepData GetStep(int index)
    {
        if (index < 0 || index >= steps.Count) return null;
        return steps[index];
    }
    
    /// <summary>
    /// Menghitung total score maksimum dari semua step.
    /// </summary>
    public int CalculateMaxScore()
    {
        int total = 0;
        foreach (var step in steps)
        {
            total += step.ScoreReward;
        }
        return total;
    }
    
    /// <summary>
    /// Menghitung bintang berdasarkan score.
    /// </summary>
    public int CalculateStars(int score)
    {
        if (score >= starThreshold3) return 3;
        if (score >= starThreshold2) return 2;
        if (score >= starThreshold1) return 1;
        return 0;
    }
}