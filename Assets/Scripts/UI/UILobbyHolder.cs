
using Mono.Cecil.Cil;
using System.Collections.Generic;
using UnityEngine;

public class UILobbyHolder : MonoBehaviour
{
    [SerializeField]
    private RectTransform _content;

    [SerializeField]
    private GameObject _entryPrefab;

    public class Lobby
    {
        public string lobbyName;
        public string lobbyCode;

        public Lobby(string n, string c)
        {
            lobbyName = n;
            lobbyCode = c;
        }
    }

    void RenderEntries(List<Lobby> _lobbyEntries)
    {
        float _lowestPos = 180;
        _content.sizeDelta = new Vector2(_content.rect.width, 700);
        foreach (Transform child in _content)
        {
            Destroy(child.gameObject);
        }
        foreach (var item in _lobbyEntries)
        {
            float yPosition = _lowestPos - 150;

            var entry = Instantiate(_entryPrefab, _content);

            entry.GetComponent<RectTransform>().anchoredPosition =
                new Vector2(0, yPosition - 150f);

            var lobbyEntry = entry.GetComponent<UILobbyEntry>();
            lobbyEntry.SetLabels(item.lobbyName, item.lobbyCode);

            _content.sizeDelta = new Vector2(_content.rect.width, _content.rect.height + 150);
            _lowestPos -= 150;
        }
    }

    private void Start()
    {
        RenderEntries(new List<Lobby> { new Lobby("my lobby 1", "ABC123"), new Lobby("my lobby 2", "DEF456"), new Lobby("my lobby 3", "GHI789"), new Lobby("my lobby 1", "ABC123"), new Lobby("my lobby 2", "DEF456"), new Lobby("my lobby 3", "GHI789") , new Lobby("my lobby 1", "ABC123"), new Lobby("my lobby 2", "DEF456"), new Lobby("my lobby 3", "GHI789") , new Lobby("my lobby 1", "ABC123"), new Lobby("my lobby 2", "DEF456"), new Lobby("my lobby 3", "GHI789") , new Lobby("my lobby 1", "ABC123"), new Lobby("my lobby 2", "DEF456"), new Lobby("my lobby 3", "GHI789") , new Lobby("my lobby 1", "ABC123"), new Lobby("my lobby 2", "DEF456"), new Lobby("my lobby 3", "GHI789") , new Lobby("my lobby 1", "ABC123"), new Lobby("my lobby 2", "DEF456"), new Lobby("my lobby 3", "GHI789") , new Lobby("my lobby 1", "ABC123"), new Lobby("my lobby 2", "DEF456"), new Lobby("my lobby 3", "GHI789") , new Lobby("my lobby 1", "ABC123"), new Lobby("my lobby 2", "DEF456"), new Lobby("my lobby 3", "GHI789") });
    }
}
