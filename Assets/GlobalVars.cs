using UnityEngine;
using TMPro;

public class GlobalVars : MonoBehaviour
{
    [SerializeField] public TMP_Text[] BoardButtons;
    public bool turn = false;
    public bool win = false;
    public string roomCode;
}
