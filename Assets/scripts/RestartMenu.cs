using System;
using UnityEngine;
using UnityEngine.UIElements;

public class RestartMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private GameObject _menuStart;

    private void Awake()
    {
        GameManager.OnGameStateChanged += GameManagerOnGameStateChanged;
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged -= GameManagerOnGameStateChanged;
    }


    private void GameManagerOnGameStateChanged(GameState state)
    {
        _menuStart.SetActive(state == GameState.Lose);
    }

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        Button buttonStart = root.Q<Button>("ButtonRestart");

        buttonStart.clicked += () => Start_game();
    }

    private void Start_game()
    {
        GameManager.Instance.UpdateGameState(GameState.InGame);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
