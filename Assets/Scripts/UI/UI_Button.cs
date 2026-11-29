using UnityEngine;
using UnityEngine.UI;

public class UI_Button : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(this.OnClick);
    }
    public void OnClick()
    {
        GetComponent<Animator>().Play("ButtonBump");
    }
}
