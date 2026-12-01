using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGameSettingsAllButton : MonoBehaviour
{
    bool isAll = false;

    [SerializeField]
    UIGameSettingsSelection selection;

    [SerializeField]
    TextMeshProUGUI label;
    
    public void OnClick()
    {
        for(int i = 0; i < selection.buttons.Length; i++)
        {
            selection.buttons[i].isOn = isAll;
            selection.buttons[i].UpdateVisuals();
            selection.UpdateSelection();
        }
        
        if (isAll)
        {
            label.text = "NONE";
        }
        else
        {
            label.text = "ALL";
        }
        isAll = !isAll;
    } 
}
