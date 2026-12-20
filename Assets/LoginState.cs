using UnityEngine;
using TMPro;

public class LoginState : MonoBehaviour
{
    [SerializeField] GlobalVars globals;

    [SerializeField] GameObject MainMenu;
    [SerializeField] GameObject CreateMenu;
    [SerializeField] GameObject LoginMenu;
    [SerializeField] GameObject RoomMenu;
    [SerializeField] GameObject WaitMenu;
    [SerializeField] GameObject GameMenu;

    [SerializeField] TMP_InputField loginUserInput;
    [SerializeField] TMP_InputField loginPassInput;
    [SerializeField] TMP_Text loginStatusText;

    [SerializeField] TMP_InputField createUserInput;
    [SerializeField] TMP_InputField createPassInput;
    [SerializeField] TMP_Text creationStatusText;

    [SerializeField] TMP_InputField roomCodeInput;
    [SerializeField] TMP_Text roomCodeText;

    [SerializeField] TMP_Text p1MessageText;
    [SerializeField] TMP_Text p2MessageText;
    [SerializeField] TMP_InputField messageTextInput;
    [SerializeField] GameObject chatInputFieldHider;

    [SerializeField] NetworkClient client;

    public void LoginButtonPressed()
    {
        string userName = loginUserInput.text;
        string passWord = loginPassInput.text;

        client.SendMessageToServer($"Login,{userName},{passWord}");
    }

    public void CreateAccountButtonPressed()
    {
        string userName = createUserInput.text;
        string passWord = createPassInput.text;

        client.SendMessageToServer($"CreateAccount,{userName},{passWord}");
    }

    public void JoinRoomButtonPressed()
    {
        client.SendMessageToServer($"JoinRoom,{roomCodeInput.text}");
        roomCodeText.text = $"Room: {roomCodeInput.text}";
        RoomMenu.SetActive(false);
        WaitMenu.SetActive(true);

        globals.roomCode = roomCodeInput.text;
    }

    public void LoginMenuButton()
    {
        MainMenu.SetActive(false);
        LoginMenu.SetActive(true);
    }
    public void CreateMenuButton()
    {
        MainMenu.SetActive(false);
        CreateMenu.SetActive(true);
    }
    public void AccountBackButton()
    {
        LoginMenu.SetActive(false);
        CreateMenu.SetActive(false);
        MainMenu.SetActive(true);
    }

    public void CreationSuccess()
    {
        creationStatusText.text = "Successfully created account!";
    }
    public void CreationFailure()
    {
        creationStatusText.text = "Failed to create account.";
    }

    public void LoginSucess()
    {
        LoginMenu.SetActive(false);
        RoomMenu.SetActive(true);
    }
    public void LoginFailure()
    {
        loginStatusText.text = "Failed to log in.";
    }
    public void RoomBackButton()
    {
        LeaveLobby();
    }

    public void GameStart()
    {
        GameCleanup();
        WaitMenu.SetActive(false);
        GameMenu.SetActive(true);
    }
    public void LeaveLobby()
    {
        client.SendMessageToServer($"LeaveRoom,{globals.roomCode}");
        WaitMenu.SetActive(false);
        GameMenu.SetActive(false);
        RoomMenu.SetActive(true);
    }

    void GameCleanup()
    {
        globals.turnStatusText.text = "Opponent's Turn";
        for (int i = 0; i < globals.BoardButtons.Length; i++)
        {
            globals.BoardButtons[i].text = "";
        }
        globals.win = false;
        globals.turn = false;
        p1MessageText.text = "";
        p2MessageText.text = "";
        chatInputFieldHider.SetActive(true);
    }
    public void ChangeSquare(int squareToChange, string squareChangeText)
    {
        globals.BoardButtons[squareToChange].text = squareChangeText;
        globals.BoardButtonBehaviors[squareToChange].CheckWin(squareChangeText);
    }
    public void YourTurn()
    {
        globals.turnStatusText.text = "Your Turn";
        globals.turn = true;
    }
    public void Spectate()
    {
        globals.turnStatusText.text = "Spectating..";
        chatInputFieldHider.SetActive(false);
    }

    public void SendSyncState()
    {
        client.SendMessageToServer($"SentSyncState,{globals.roomCode},{globals.BoardButtons[0].text},{globals.BoardButtons[1].text},{globals.BoardButtons[2].text},{globals.BoardButtons[3].text},{globals.BoardButtons[4].text},{globals.BoardButtons[5].text},{globals.BoardButtons[6].text},{globals.BoardButtons[7].text},{globals.BoardButtons[8].text}");
    }

    public void Synchronize(string[] buttonTexts)
    {
        globals.BoardButtons[0].text = buttonTexts[1];
        globals.BoardButtons[1].text = buttonTexts[2];
        globals.BoardButtons[2].text = buttonTexts[3];
        globals.BoardButtons[3].text = buttonTexts[4];
        globals.BoardButtons[4].text = buttonTexts[5];
        globals.BoardButtons[5].text = buttonTexts[6];
        globals.BoardButtons[6].text = buttonTexts[7];
        globals.BoardButtons[7].text = buttonTexts[8];
        globals.BoardButtons[8].text = buttonTexts[9];
    }

    public void P1Message(string messageContent)
    {
        p1MessageText.text = messageContent;
    }
    public void P2Message(string messageContent)
    {
        p2MessageText.text = messageContent;
    }
    public void SendMessageToDisplay()
    {
        client.SendMessageToServer($"SendMessage,{globals.roomCode},{messageTextInput.text}");
    }
}
