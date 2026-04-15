using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void AddScore(int value)
    {
        score += value;
        Debug.Log("Puntuación: " + score);
        
        // Actualizar UI
        UIManager.Instance.UpdateScore(score);
    }
}
