using UnityEngine;

public class UIGameSettingsSelection : MonoBehaviour
{
    public UIGameSettingsButton[] buttons;

    public bool[] buttonBools = new bool[8];

    private void Start()
    {
        UpdateSelection();
    }
    public void UpdateSelection()
    {
        for(int i =0; i < buttons.Length; i++)
        {
            buttonBools[i] = buttons[i].isOn;
        }
    }
}
