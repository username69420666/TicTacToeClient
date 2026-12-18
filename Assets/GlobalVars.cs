using UnityEngine;
using TMPro;

public class GlobalVars : MonoBehaviour
{
    [SerializeField] public TMP_Text[] BoardButtons;
    [SerializeField] public TicTacBehavior[] BoardButtonBehaviors;
    [SerializeField] public TMP_Text turnStatusText;
    public bool turn = false;
    public bool win = false;
    public string roomCode;
}
