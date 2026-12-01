using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIGameSettingsButton : MonoBehaviour
{
    public bool isOn = true;
    [SerializeField]
    Material grey;
    [SerializeField]
    Material normal;
    [SerializeField]
    Image childImage;

    public void OnClick()
    {
        isOn = !isOn;
        UpdateVisuals();
    }

    public void UpdateVisuals()
    {
        if (!isOn)
        {
            this.GetComponent<Image>().material = grey;
            childImage.material = grey;
        }
        else
        {
            this.GetComponent<Image>().material = normal;
            childImage.material = normal;
        }
    }
}
