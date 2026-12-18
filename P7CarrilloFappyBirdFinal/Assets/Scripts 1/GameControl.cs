using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{
    //Creating the variables i need for this script 
    public GameObject gameOverText;
    public bool gameOver = false;

    public static GameControl instance;

    public float scrollSpeed = -1.5f;
    private float  score = 0;
    public Text scoreText;

    // Use this for initalization
    void Awake ()
    {
        if (instance == null) {
            instance = this;
        } else if (instance != this)
        { 
            Destroy (gameObject);
        }  
     }
    // Start is called before the first frame update
    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {

        if (gameOver == true && Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene ().buildIndex);
        }
    }
    public void BirdScored()
    {
        //check if the game is over, if so, return and do not allow any further scoring
        if (gameOver)
            return;
        //if the game is not over, add 1 to the score
        score++;
        scoreText.text = "Score: " + score.ToString();
    }

    public void BirdDied()
    {
        gameOverText.SetActive(true);
        gameOver = true;
    }
 }
