using UnityEngine;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    private Text scoreText;
    private ScoreManager scoreManager;
    
    private void Start()
    {
        scoreText = GetComponent<Text>();
        scoreManager = FindObjectOfType<ScoreManager>();
        
        if (scoreText == null)
        {
            Debug.LogError("ScoreUI: Text component not found!");
        }
        if (scoreManager == null)
        {
            Debug.LogError("ScoreUI: ScoreManager not found in scene!");
        }
    }
    
    private void Update()
    {
        if (scoreManager != null && scoreText != null)
        {
            float score = scoreManager.GetScore();
            scoreText.text = $"Score: {Mathf.RoundToInt(score)}";
        }
    }

}
