using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDeviceAssigner : MonoBehaviour
{
    public PlayerInput[] players; // Assign in Inspector

    void Start()
    {
        if(PlayerPrefs.GetInt("p1") == PlayerPrefs.GetInt("p2"))
        {
            PlayerPrefs.SetInt("p1", 0);
            PlayerPrefs.SetInt("p2", 1);
        }
        //PlayerPrefs.SetInt("p1", 0);
        //PlayerPrefs.SetInt("p2", 1);
        var gamepads = Gamepad.all;
        //Debug.Log("total con ===== " + gamepads.Count);
        for (int i = 0; i < players.Length; i++)
        {
            if (i < gamepads.Count)
            {
                // Assign gamepad i to player i
                //players[i].SwitchCurrentControlScheme("Gamepad", gamepads[i]);
                players[0].SwitchCurrentControlScheme("Gamepad", gamepads[PlayerPrefs.GetInt("p1")]);
                players[1].SwitchCurrentControlScheme("Gamepad", gamepads[PlayerPrefs.GetInt("p2")]);
                Debug.Log($"Assigned {gamepads[i].deviceId} to Player {i + 1}");
            }
            else
            {
                Debug.LogWarning("Not enough gamepads for all players!");
            }
        }
    }


    public void SwapControllers()
    {
        var gamepads = Gamepad.all;
        if (PlayerPrefs.GetInt("p1") == 0)
        {
            PlayerPrefs.SetInt("p1", 1);
        }
        else if (PlayerPrefs.GetInt("p1") == 1)
        {
            PlayerPrefs.SetInt("p1", 0);
        }

        if (PlayerPrefs.GetInt("p2") == 0)
        {
            PlayerPrefs.SetInt("p2", 1);
        }
        else if (PlayerPrefs.GetInt("p2") == 1)
        {
            PlayerPrefs.SetInt("p2", 0);
        }

        players[0].SwitchCurrentControlScheme("Gamepad", gamepads[PlayerPrefs.GetInt("p1")]);
        players[1].SwitchCurrentControlScheme("Gamepad", gamepads[PlayerPrefs.GetInt("p2")]);

    }

}
