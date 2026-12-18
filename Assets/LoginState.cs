using UnityEngine;
using TMPro;

public class LoginState : MonoBehaviour
{
    [SerializeField] TMP_InputField loginUserInput;
    [SerializeField] TMP_InputField loginPassInput;
    [SerializeField] NetworkClient client;

    public void LoginButtonPressed()
    {
        string userName = loginUserInput.text;
        string passWord = loginPassInput.text;

        client.SendMessageToServer($"Login,{userName},{passWord}");
    }
}
