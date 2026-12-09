using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using UnityEngine;

public class GameControl : MonoBehaviour
{
    //Creating the variables i need for this script 
    public GameObject gameOverText;
    public bool gameOver = false;

    public static GameControl instance;

    //Awake is called before the start function
    void Awake
    { 
        //Check if instance already exists
        if (instance == null)
        {
           //if not, set instance to this
           instance = this;
        }
        //if instance already exists and it's not this:
        else if (instance != this);
        {
         //Then destroy this,
        }














        // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BirdDied()
    {

        //set the game over text to active
        gameOverText.SetActive(True);
    }
}
