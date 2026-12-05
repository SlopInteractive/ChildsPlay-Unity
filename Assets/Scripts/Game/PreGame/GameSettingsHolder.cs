using System;
using UnityEngine;

public class GameSettingsHolder : MonoBehaviour
{
    public static GameSettingsHolder Instance { get; private set; }
    public string LobbyName = "";
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    public GameMetadata CurrentGameSettings { get; set; }
    public int ExpectedPlayers { get; set; }
    public string[] FinalStandings { get; private set; } = Array.Empty<string>();

    public void SetFinalStandings(string[] standings)
    {
        FinalStandings = standings ?? Array.Empty<string>();
    }
}