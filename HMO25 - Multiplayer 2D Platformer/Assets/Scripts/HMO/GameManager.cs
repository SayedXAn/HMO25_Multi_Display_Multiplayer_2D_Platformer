using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public GameObject[] gameWinPanel;
    public TMP_Text[] gameWinText;
    public int[] scores = { 0, 0, 0, 0};
    public TMP_Text[] scoreTexts;
    private bool gameOn = false;
    private static bool hasRestarted = false;
    public AudioSource AS;
    public AudioClip[] sfx; //0-point 1-death 2-win
    //public TMP_InputField[] rfid_inputFields;
    //private string[] rfids = { "", "", "", ""};
    public GameObject rfidPanel;
    public int timerCount = 120;
    public TMP_Text[] timerTexts;
    //public TMP_Text amiDebugText;
    public PlayerDeviceAssigner PDA;
    void Start()
    {

        if (hasRestarted)
        {
            StartGameButton();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
        if(Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartScene();
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !gameOn)
        {
            StartGameButton();
        }
        if(Keyboard.current.pKey.wasPressedThisFrame)
        {
            PDA.SwapControllers();
        }
    }

    public void GameWin(int id)
    {
        AS.clip = sfx[2];
        AS.Play();
        gameOn = false;

        if(scores[0] > scores[1])
        {
            gameWinPanel[0].gameObject.SetActive(true);
            gameWinText[0].text = "Black" + " wins";
        }
        if (scores[1] > scores[0])
        {
            gameWinPanel[1].gameObject.SetActive(true);
            gameWinText[1].text = "White" + " wins";
        }

    }

    public void CheckWhoIsWinnerWhenTimeOver()
    {
        gameOn = false;
        //Debug.Log("Time Seshhhhhhhhhhhhhhhhhhhhhhhh");

        for (int i = 0; i < scores.Length; i++)
        {
            gameWinPanel[i].gameObject.SetActive(true);
            gameWinText[i].text = "Time's up!\nYour score: " + scores[i];           
        }
    }

    

    public void OrbHitScoreCount(int id)
    {
        //Debug.Log("Ami player "+ id + " ami paisi 10");
        //amiDebugText.text = "Ami player " + id + " ami paisi 10";
        scores[id] += 10;
        scoreTexts[id].text = "Score: " + scores[id].ToString();
        AS.clip = sfx[0];
        AS.Play();
    }

    public void StartGameButton()
    {
        int playerCount = 2;
        if(playerCount > 0)
        {
            gameOn = true;
            rfidPanel.SetActive(false);
            StartCountDown();
        }
        else
        {
            //no player
        }
    }

    public bool IsGameOn()
    {
        return gameOn;
    }
    public void RestartScene()
    {
        hasRestarted = true;        
        SceneManager.LoadScene("Cox Carnival");
    }
    public void StartCountDown()
    {
        StartCoroutine(CountDownTimer());
    }
    IEnumerator CountDownTimer()
    {
        yield return new WaitForSeconds(1f);
        timerCount--;
        foreach(TMP_Text text in timerTexts)
        {
            text.text = timerCount.ToString() + "s";
        }
        if(!gameOn)
        {
            StopCoroutine(CountDownTimer());
            foreach (TMP_Text text in timerTexts)
            {
                text.text = "00s";
            }
        }
        else if(timerCount > 0)
        {
            StartCoroutine(CountDownTimer());
        }
        else if(timerCount == 0)
        {
            CheckWhoIsWinnerWhenTimeOver();
        }
    }

    
}

[System.Serializable]
public class ScoreResponse
{
    public string rfid;
    public int game_id;
    public int score;
    public string user_name;
    public int total_points;
}

[System.Serializable]
public class UpdateScoreResponse
{
    public string rfid;
    public string user_name;
    public string updated_games;
    public int total_points;
    public string message;
}
