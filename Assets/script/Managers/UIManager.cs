using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private GameObject levelStartPanel;
    [SerializeField] private GameObject stepSuccessPanel;
    [SerializeField] private GameObject stepFailPanel;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject gameOverPanel;
    
    [Header("Gameplay UI")]
    [SerializeField] private TextMeshProUGUI stepNameText;
    [SerializeField] private TextMeshProUGUI stepDescriptionText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI customerNameText;
    [SerializeField] private TextMeshProUGUI customerProblemText;
    [SerializeField] private Image customerAvatarImage;
    
    [Header("Level Complete")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private Image[] starImages;
    
    [Header("Game Over")]
    [SerializeField] private TextMeshProUGUI gameOverReasonText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button homeButton;
    
    private void Start()
    {
        retryButton?.onClick.AddListener(() => LevelManager.Instance?.RetryLevel());
        homeButton?.onClick.AddListener(() => LevelManager.Instance?.ReturnToMenu());
    }
    
    public void ShowLevelStart(LevelData level)
    {
        HideAllPanels();
        levelStartPanel?.SetActive(true);
    }
    
    public void ShowStepStart(RepairStepData step)
    {
        HideAllPanels();
        gameplayPanel?.SetActive(true);
        
        stepNameText.text = step.StepName;
        stepDescriptionText.text = step.StepDescription;
    }
    
    public void ShowCustomerProblem(string name, string problem, Sprite avatar)
    {
        customerNameText.text = name;
        customerProblemText.text = problem;
        if (avatar != null) customerAvatarImage.sprite = avatar;
    }
    
    public void ShowStepSuccess(RepairStepData step)
    {
        stepSuccessPanel?.SetActive(true);
        // Auto hide
        Invoke(nameof(HideStepSuccess), 1.5f);
    }
    
    public void ShowStepFailure(RepairStepData step, int remainingLives)
    {
        stepFailPanel?.SetActive(true);
        Invoke(nameof(HideStepFail), 1.5f);
    }
    
    public void ShowLevelComplete(int score, int stars)
    {
        HideAllPanels();
        levelCompletePanel?.SetActive(true);
        finalScoreText.text = score.ToString();
        
        for (int i = 0; i < starImages.Length; i++)
        {
            starImages[i].color = i < stars ? Color.yellow : Color.gray;
        }
    }
    
    public void ShowGameOver(string reason)
    {
        HideAllPanels();
        gameOverPanel?.SetActive(true);
        gameOverReasonText.text = reason;
    }
    
    public void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }
    
    public void UpdateLives(int lives)
    {
        livesText.text = $"Lives: {lives}";
    }
    
    public void UpdateTimer(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
    
    private void HideAllPanels()
    {
        levelStartPanel?.SetActive(false);
        gameplayPanel?.SetActive(false);
        stepSuccessPanel?.SetActive(false);
        stepFailPanel?.SetActive(false);
        levelCompletePanel?.SetActive(false);
        gameOverPanel?.SetActive(false);
    }
    
    private void HideStepSuccess() => stepSuccessPanel?.SetActive(false);
    private void HideStepFail() => stepFailPanel?.SetActive(false);
}