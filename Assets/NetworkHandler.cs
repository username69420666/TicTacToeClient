using UnityEngine;

public class NetworkHandler : MonoBehaviour
{
    [SerializeField] LoginState loginState;
    public void Handle(string msg)
    {
        string[] msgArray = msg.Split(',');

        switch (msgArray[0])
        {
            case "CreateAccountSuccess":
                loginState.CreationSuccess();
                break;
            case "CreateAccountFailure":
                loginState.CreationFailure();
                break;

            case "LoginSuccess":
                loginState.LoginSucess();
                break;
            case "LoginFailure":
                loginState.LoginFailure();
                break;

            case "StartGame":
                loginState.GameStart();
                break;
            case "ChangeSquare":
                int squareToChange = int.Parse(msgArray[1]);
                string squareChangeText = msgArray[2];
                loginState.ChangeSquare(squareToChange, squareChangeText);
                break;
            case "YourTurn":
                loginState.YourTurn();
                break;
            case "Spectate":
                loginState.Spectate();
                break;
            case "LobbyLeft":
                loginState.LeaveLobby();
                break;
            case "SyncRequest":
                loginState.SendSyncState();
                break;
            case "Sync":
                loginState.Synchronize(msgArray);
                break;
            case "DisplayP1Mesage":
                loginState.P1Message(msgArray[1]);
                break;
            case "DisplayP2Mesage":
                loginState.P2Message(msgArray[1]);
                break;
        }
    }
}
