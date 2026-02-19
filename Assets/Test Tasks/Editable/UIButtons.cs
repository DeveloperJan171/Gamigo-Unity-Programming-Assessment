using UnityEngine;
using TestTask.Editable;

// The file name must be UIButtons.cs
public class UIButtons : MonoBehaviour
{
    // Link to 'Login' button OnClick()
    public void OnLoginClick()
    {
        Debug.Log("UI: Login Button Pressed");
        ClientPacketsHandler.SendLoginRequest();
    }

    // Link to 'Request Colors' button OnClick()
    public void OnRequestColorsClick()
    {
        Debug.Log("UI: Request Colors Button Pressed");
        ClientPacketsHandler.RequestColors();
    }

    // Link to 'Damage Monster' button OnClick()
    public void OnDamageMonsterClick()
    {
        Debug.Log("UI: Damage Button Pressed");
        ClientPacketsHandler.SendDamageRequest();
    }
}