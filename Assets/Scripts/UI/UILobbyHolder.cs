
using System;
using System.Collections.Generic;
using PurrNet.Lobby;
using UnityEngine;

public class UILobbyHolder : MonoBehaviour
{
    [SerializeField]
    private RectTransform _content;

    [SerializeField]
    private GameObject _entryPrefab;

    private void RenderEntries(IReadOnlyList<LobbyInfo> lobbyEntries)
    {
        foreach (Transform child in _content)
        {
            Destroy(child.gameObject);
        }

        const float spacing = 30f;
        var entryRect = _entryPrefab.GetComponent<RectTransform>();
        var rowHeight = entryRect.rect.height;
        var rowSpacing = rowHeight + spacing;
        _content.sizeDelta = new Vector2(_content.sizeDelta.x, Mathf.Max(700f, lobbyEntries.Count * rowSpacing));

        for (var i = 0; i < lobbyEntries.Count; i++)
        {
            var lobby = lobbyEntries[i];
            var entry = Instantiate(_entryPrefab, _content, false);
            
            var rectTransform = entry.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 1f);
            rectTransform.anchorMax = new Vector2(0.5f, 1f);
            rectTransform.anchoredPosition = new Vector2(0f, -(rowHeight / 2f + spacing / 2f + i * rowSpacing));
            
            var lobbyEntry = entry.GetComponent<UILobbyEntry>();
            lobbyEntry.SetLabels(lobby.name, lobby.code);
        }
    }

    private async void Start()
    {
        try
        {
            var lobbyManager = GameLobbyManager.Instance;
            if (lobbyManager == null)
            {
                Debug.LogError("Cannot render lobbies because GameLobbyManager is not available.", this);
                return;
            }

            var lobbies = await lobbyManager.QueryLobbies();
            if (this != null)
            {
                RenderEntries(lobbies);
            }
        }
        catch (Exception e)
        {
            throw; // TODO handle exception
        }
    }
}
