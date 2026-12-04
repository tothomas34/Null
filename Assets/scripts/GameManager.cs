using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    public GameState State;

    public static event Action<GameState> OnGameStateChanged;


    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateGameState(GameState.Start);
    }
    public void UpdateGameState(GameState newState)
    {
        State = newState;

        switch (newState)
        {
            case GameState.Start:
                Time.timeScale = 0f;
                break;
            case GameState.InGame:
                Time.timeScale = 1f;
                InGamefunc();
                break;
            case GameState.Lose:
                Time.timeScale = 0f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                break;
            case GameState.Win:
                Time.timeScale = 0f;
                break;
            default:
                break;
        }
        OnGameStateChanged?.Invoke(newState);
    }

    private void InGamefunc()
    {
        Debug.Log("INGAME");
    }
}

public enum GameState
{
    Start,
    InGame,
    Lose,
    Win

}
