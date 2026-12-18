using UnityEngine;
using TMPro;

public class TicTacBehavior : MonoBehaviour
{
    [SerializeField] NetworkClient client;
    [SerializeField] GlobalVars globals;
    
    [SerializeField] TMP_Text winConText0_0;
    [SerializeField] TMP_Text winConText0_1;

    [SerializeField] TMP_Text winConText1_0;
    [SerializeField] TMP_Text winConText1_1;

    [SerializeField] TMP_Text winConText2_0;
    [SerializeField] TMP_Text winConText2_1;

    [SerializeField] TMP_Text winConText3_0;
    [SerializeField] TMP_Text winConText3_1;

    public void ButtonPress(int buttonNo)
    {
        int storedButtonNo = buttonNo;
        string textToChange = globals.BoardButtons[storedButtonNo].text;

        if (CanPlay(textToChange))
        {
            client.SendMessageToServer($"PlaySquare,{globals.roomCode},{storedButtonNo}");
            globals.turn = false;
            globals.turnStatusText.text = "Opponent's Turn";
        }
    }
    bool CanPlay(string textToChange)
    {
        if (globals.turn && !globals.win && textToChange == "")
            return true;
        return false;
    }
    public void CheckWin(string textToChange)
    {
        if (textToChange != "")
            if (winConText0_0.text == textToChange && winConText0_1.text == textToChange
                    || winConText1_0.text == textToChange && winConText1_1.text == textToChange
                    || winConText2_0.text == textToChange && winConText2_1.text == textToChange
                    || winConText3_0.text == textToChange && winConText3_1.text == textToChange)
            {
                globals.turnStatusText.text = "Game Over";
                globals.win = true;
            }
    }
}
