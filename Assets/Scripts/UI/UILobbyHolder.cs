using UnityEditor;
using UnityEngine;

public class UILobbyHolder : MonoBehaviour
{
    [SerializeField]
    private RectTransform _content;

    [SerializeField]
    private GameObject _entryPrefab;

    private GameObject[] _lobbyEntries;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void AddEntry(string name, string code)
    {
        var entry = Instantiate<GameObject>(_entryPrefab);

        Vector2 position = _lobbyEntries.Length != 0 ? new Vector2(0, 0) : _lobbyEntries[_lobbyEntries.Length-1].GetComponent<RectTransform>().anchoredPosition;

        //CONTINUE HERE
    }
}
