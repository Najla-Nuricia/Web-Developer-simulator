using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// Manager utama untuk mengontrol flow level.
/// Membaca data dari ScriptableObject dan mengatur step-step.
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    
    [Header("Data")]
    [SerializeField] private LevelData currentLevelData;
    
    [Header("References")]
    [SerializeField] private DiagramGameplayController diagramController;
    [SerializeField] private UIManager uiManager;
    
    [Header("Settings")]
    [SerializeField] private bool autoStartLevel = true;
    
    // State
    private int currentStepIndex = 0;
    private int currentScore = 0;
    private int remainingLives;
    private float levelTimer;
    private bool isLevelActive = false;
    private RepairStepData currentStep;
    
    // Tracking
    private List<bool> stepResults = new List<bool>();
    private Dictionary<string, object> stepProgressData = new Dictionary<string, object>();
    
    // Events
    public event Action OnLevelStarted;
    public event Action OnLevelCompleted;
    public event Action OnGameOver;
    public event Action<int> OnStepStarted;      // stepIndex
    public event Action<int, bool> OnStepEnded;  // stepIndex, isSuccess
    public event Action<int> OnScoreChanged;     // newScore
    
    // Properties
    public LevelData CurrentLevel => currentLevelData;
    public int CurrentStepIndex => currentStepIndex;
    public int CurrentScore => currentScore;
    public int RemainingLives => remainingLives;
    public float LevelTimer => levelTimer;
    public bool IsLevelActive => isLevelActive;
    public RepairStepData CurrentStep => currentStep;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    private void Start()
    {
        if (autoStartLevel && currentLevelData != null)
        {
            StartLevel(currentLevelData);
        }
    }
    
    private void Update()
    {
        if (isLevelActive && currentLevelData.TotalTimeLimit > 0)
        {
            levelTimer -= Time.deltaTime;
            if (levelTimer <= 0)
            {
                levelTimer = 0;
                TriggerGameOver("Waktu habis!");
            }
        }
    }
    
    /// <summary>
    /// Mulai level baru.
    /// </summary>
    public void StartLevel(LevelData levelData)
    {
        currentLevelData = levelData;
        currentStepIndex = 0;
        currentScore = 0;
        remainingLives = levelData.MaxLives;
        levelTimer = levelData.TotalTimeLimit;
        stepResults.Clear();
        stepProgressData.Clear();
        isLevelActive = true;
        
        OnLevelStarted?.Invoke();
        uiManager?.ShowLevelStart(levelData);
        
        // Mulai step pertama setelah delay
        Invoke(nameof(StartCurrentStep), 1.5f);
    }
    
    /// <summary>
    /// Mulai step saat ini.
    /// </summary>
    public void StartCurrentStep()
    {
        if (currentStepIndex >= currentLevelData.StepCount)
        {
            LevelClear();
            return;
        }
        
        currentStep = currentLevelData.GetStep(currentStepIndex);
        
        if (currentStep == null)
        {
            Debug.LogError($"Step {currentStepIndex} is null!");
            return;
        }
        
        // Setup UI
        uiManager?.ShowStepStart(currentStep);
        
        // Route ke controller yang sesuai berdasarkan tipe step
        SetupStepController(currentStep);
        
        OnStepStarted?.Invoke(currentStepIndex);
    }
    
    /// <summary>
    /// Route step ke controller yang sesuai menggunakan Polymorphism.
    /// </summary>
    private void SetupStepController(RepairStepData step)
    {
        // Disable semua controller dulu
        diagramController?.gameObject.SetActive(false);
        
        // Aktifkan controller berdasarkan tipe
        switch (step)
        {
            case DiagramStepData diagramStep:
                diagramController.gameObject.SetActive(true);
                diagramController.Initialize(diagramStep);
                break;
                
            // Tambahkan tipe step baru di sini:
            // case EnvEditorStepData envStep:
            //     envEditorController.Initialize(envStep);
            //     break;
                
            default:
                Debug.LogError($"No controller for step type: {step.GetType().Name}");
                break;
        }
    }
    
    /// <summary>
    /// Dipanggil oleh controller saat player submit jawaban.
    /// </summary>
    public void SubmitStepResult(bool isCorrect, object resultData = null)
    {
        stepResults.Add(isCorrect);
        stepProgressData[currentStep.StepId] = resultData;
        
        if (isCorrect)
        {
            // Tambah score
            currentScore += currentStep.ScoreReward;
            OnScoreChanged?.Invoke(currentScore);
            
            uiManager?.ShowStepSuccess(currentStep);
            
            // Delay lalu lanjut step berikutnya
            Invoke(nameof(AdvanceToNextStep), 2f);
        }
        else
        {
            // Kurangi nyawa
            remainingLives--;
            uiManager?.UpdateLives(remainingLives);
            
            if (remainingLives <= 0)
            {
                TriggerGameOver("Nyawa habis! Website gagal diperbaiki.");
            }
            else
            {
                uiManager?.ShowStepFailure(currentStep, remainingLives);
                // Retry step yang sama
                Invoke(nameof(StartCurrentStep), 2f);
            }
        }
        
        OnStepEnded?.Invoke(currentStepIndex, isCorrect);
    }
    
    /// <summary>
    /// Lanjut ke step berikutnya.
    /// </summary>
    private void AdvanceToNextStep()
    {
        currentStepIndex++;
        StartCurrentStep();
    }
    
    /// <summary>
    /// Level selesai semua step.
    /// </summary>
    private void LevelClear()
    {
        isLevelActive = false;
        
        int stars = currentLevelData.CalculateStars(currentScore);
        
        uiManager?.ShowLevelComplete(currentScore, stars);
        OnLevelCompleted?.Invoke();
        
        // Save progress (opsional)
        SaveLevelProgress();
    }
    
    /// <summary>
    /// Trigger Game Over.
    /// </summary>
    private void TriggerGameOver(string reason)
    {
        isLevelActive = false;
        
        uiManager?.ShowGameOver(reason);
        OnGameOver?.Invoke();
    }
    
    /// <summary>
    /// Retry level dari awal.
    /// </summary>
    public void RetryLevel()
    {
        StartLevel(currentLevelData);
    }
    
    /// <summary>
    /// Kembali ke menu utama.
    /// </summary>
    public void ReturnToMenu()
    {
        // Scene loading logic di sini
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    
    private void SaveLevelProgress()
    {
        // Implementasi save system (PlayerPrefs, JSON, dll)
        string key = $"Level_{currentLevelData.LevelId}_Stars";
        int existingStars = PlayerPrefs.GetInt(key, 0);
        int newStars = currentLevelData.CalculateStars(currentScore);
        PlayerPrefs.SetInt(key, Mathf.Max(existingStars, newStars));
    }
    
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}