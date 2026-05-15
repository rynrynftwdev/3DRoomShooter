using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEditor.Experimental.GraphView;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

//Manages Health, UI, message, and win/lose logic

public class GameManager3D : MonoBehaviour
{
    //Make the object for the singleton loop
    public static GameManager3D Instance;

    //UI Elements
    [Header("UI")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI messageText;

    //Gameover Bool
    private bool gameOver = false;

    //void to set the singleton loop
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    

    // Start is called before the first frame update
    void Start()
    {
       // UpdateHealthUI(0, 0);
        ShowMessage("");
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void UpdateHealthUI(int current, int max)
    {
        if (healthText != null)
        {
            healthText.text = $"Health: {current}/{max}";
        }
    }

    public void ShowMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg ;
        }
    }

    public void Win()
    {
        gameOver = true;
        ShowMessage("YAY YOU WIN!! :D Press R to Restart");
    }
    public void Lose()
    {
        gameOver = true;
        ShowMessage("GAME OVER! You Lose!! D: Press R to Restart");
    }
}
