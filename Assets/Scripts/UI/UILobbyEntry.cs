using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILobbyEntry : MonoBehaviour
{
    public string LobbyName;
    public string LobbyCode;

    [SerializeField]
    private TextMeshProUGUI _nameLabel;

    [SerializeField]
    private TextMeshProUGUI _codeLabel;

    [SerializeField]
    private Button _button;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _button.onClick.AddListener(this.OnJoin);
    }

    public void SetLabels(string n, string c)
    {
        _nameLabel.text = n;
        _codeLabel.text = c;
    }

    public void OnJoin()
    {
        //Do sth here kap
    }
}
