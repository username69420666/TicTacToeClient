using UnityEngine;
using TMPro;

public class LoginState : MonoBehaviour
{
    [SerializeField] TMP_InputField loginUserInput;
    [SerializeField] TMP_InputField loginPassInput;
    [SerializeField] NetworkClient client;
    
    void Start()
    {
        client.SendMessageToServer("Hi!");
    }

    void LoginButtonPressed()
    {
        string userName = loginUserInput.text;
        string passWord = loginPassInput.text;

        client.SendMessageToServer($"{userName}," + $"{passWord}");
    }

    void Update()
    {
        
    }
}
