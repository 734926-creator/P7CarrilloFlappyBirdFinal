using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControl : MonoBehaviour
{
    //Creating the variables i need for this script 
    public static GameControl instance;
    public GameObject gameOverText;
    public bool gameOver = false;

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

    public void BirdDied()
    {
        gameOverText.SetActive(true);
        gameOver = true;
    }
 }
