using TMPro;
using UnityEngine;

public class UIReadyButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool _ready = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Click()
    {
        _ready = !_ready;
        transform.parent.gameObject.GetComponent<PlayerForm>().Ready(_ready);
        transform.Find("Text").gameObject.GetComponent<TextMeshProUGUI>().text = _ready ? "Cancel" : "Ready";
    }
}
