using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILobbyEntry : MonoBehaviour
{
    public string LobbyName = "Lobby Name";
    public string LobbyCode = "123ABC";

    [SerializeField]
    private TextMeshProUGUI _nameLabel;

    [SerializeField]
    private TextMeshProUGUI _codeLabel;

    [SerializeField]
    private Button _button;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _nameLabel.text = LobbyName;
        _nameLabel.text = LobbyCode;

        _button.onClick.AddListener(this.OnJoin);
    }

    public void OnJoin()
    {
        //Do sth here kap
    }
}
