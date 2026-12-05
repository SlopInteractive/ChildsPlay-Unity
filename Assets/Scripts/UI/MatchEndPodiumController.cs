using System.Collections.Generic;
using System.Linq;
using PurrNet.Lobby;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MatchEndPodiumController : MonoBehaviour
{
    private static readonly string[] PodiumLabels =
    {
        "FirstPlace",
        "SecondPlace",
        "ThirdPlace",
        "Fourth"
    };

    private void Start()
    {
        var menuButton = GetComponentsInChildren<Button>(true)
            .FirstOrDefault(button => button.gameObject.name == "Menu");
        
        menuButton.onClick.AddListener(ReturnToMainMenu);

        var standings = GameSettingsHolder.Instance != null
            ? GameSettingsHolder.Instance.FinalStandings
            : null;

        var labels = new Dictionary<string, TMP_Text>();
        foreach (var label in GetComponentsInChildren<TMP_Text>(true))
        {
            labels[label.gameObject.name] = label;
        }

        for (var i = 0; i < PodiumLabels.Length; i++)
        {
            if (!labels.TryGetValue(PodiumLabels[i], out var label))
            {
                Debug.LogError($"Match-end podium is missing the '{PodiumLabels[i]}' label.", this);
                continue;
            }

            var hasPlayer = i < standings.Length;
            label.gameObject.SetActive(hasPlayer);
            if (hasPlayer)
                label.text = standings[i];
        }

        if (labels.TryGetValue("Label", out var winnerLabel))
        {
            winnerLabel.text = $"{standings[0]} WON";
        }
        else
        {
            Debug.LogError("Match-end podium is missing the winner banner label.", this);
        }
            

        var scoreboard = FindAnyObjectByType<UIScoreboard>();
        var lobby = GameLobbyManager.Instance != null ? GameLobbyManager.Instance.CurrentLobby : null;
        if (lobby != null)
        {
            scoreboard.SetPlayersFromLobby(lobby);    
        }

        scoreboard.PullUp();
    }

    private void ReturnToMainMenu()
    {
        var persistentScene = SceneManager.GetSceneByName("DontDestroyOnLoad");
        if (persistentScene.IsValid())
        {
            foreach (var persistentObject in persistentScene.GetRootGameObjects())
            {
                Destroy(persistentObject);
            }
        }

        SceneTransition.Instance.TransitionToScene("MainMenu");
    }
}
