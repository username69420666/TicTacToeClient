using UnityEngine;
using TMPro;

public class TicTacBehavior : MonoBehaviour
{
    [SerializeField] GlobalVars globals;
    
    [SerializeField] TMP_Text winConText0_0;
    [SerializeField] TMP_Text winConText0_1;

    [SerializeField] TMP_Text winConText1_0;
    [SerializeField] TMP_Text winConText1_1;

    [SerializeField] TMP_Text winConText2_0;
    [SerializeField] TMP_Text winConText2_1;

    [SerializeField] TMP_Text winConText3_0;
    [SerializeField] TMP_Text winConText3_1;

    public void ButtonPress(TMP_Text buttonText)
    {
        if (!globals.win && buttonText.text == "")
        {
            if (!globals.turn)
                buttonText.text = "X";
            else
                buttonText.text = "O";
            globals.turn = !globals.turn;

            if (winConText0_0.text == buttonText.text && winConText0_1.text == buttonText.text
                || winConText1_0.text == buttonText.text && winConText1_1.text == buttonText.text
                || winConText2_0.text == buttonText.text && winConText2_1.text == buttonText.text
                || winConText3_0.text == buttonText.text && winConText3_1.text == buttonText.text)
            {
                Debug.Log("Win!");
                globals.win = true;
            }
        }
    }
}
