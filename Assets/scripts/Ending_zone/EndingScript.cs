using UnityEngine;

public class EndingScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        GameManager.OnGameStateChanged += GameManagerOnGameStateChanged;
    }

    private void OnDestroy()
    {
        GameManager.OnGameStateChanged -= GameManagerOnGameStateChanged;
    }

    private void OnTriggerEnter(Collider other)
    {
        GameManager.Instance.UpdateGameState(GameState.Win);
    }
    private void GameManagerOnGameStateChanged(GameState state)
    {
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
