using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    
    private Vector3 startingPosition;
    private float currentScore;
    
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
        // Record the starting position of the player/wheel
        if (transform.parent != null)
        {
            startingPosition = transform.parent.position;
        }
        else
        {
            startingPosition = transform.position;
        }
        currentScore = 0;
    }
    
    private void Update()
    {
        // Calculate distance from starting position, divide by 10
        Vector3 currentPosition = transform.parent != null ? transform.parent.position : transform.position;
        float distanceMoved = Vector3.Distance(startingPosition, currentPosition);
        currentScore = Mathf.Max(0, distanceMoved / 10f);
    }

    
    public float GetScore()
    {
        return currentScore;
    }
    
    public void ResetScore()
    {
        startingPosition = transform.parent != null ? transform.parent.position : transform.position;
        currentScore = 0;
    }
}
