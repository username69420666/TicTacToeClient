using UnityEngine;

public class NetworkHandler : MonoBehaviour
{
    public void Handle(string msg)
    {
        string[] msgArray = msg.Split(',');

        switch (msgArray[0])
        {
            case "Room":
                Debug.Log("Do Something");
                break;
        }
    }
}
