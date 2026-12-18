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
        client.SendMessageToServer($"LeaveRoom,{globals.roomCode}");
        WaitMenu.SetActive(false);
        GameMenu.SetActive(false);
        RoomMenu.SetActive(true);

        GameCleanup();
    }

    public void GameStart()
    {
        WaitMenu.SetActive(false);
        GameMenu.SetActive(true);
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
}
