using JetBrains.Annotations;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class GameStateManager : MonoBehaviour
{


    //gameobjects
    public RocketScript rocketScript;
    public GameObject rocket;
    public FuelScript fuelScript;
    public GameObject rock;
    public GameObject gameOverScreen;


    //variables
    public int fuelLeft = 50;
    public bool addPoints = false;
    
    //for scoring
    public float timer = 0;
    public float pointsTime = 1;
    public int points = 0;
    public Text score;
    public Text finalScore;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (rocket.transform.position.y < -2.25)
        {
            addPoints=false;
            fuelLeft=0;
            finalScore.text = points.ToString();
            gameOverScreen.SetActive(true);
        }


    }

    void FixedUpdate()
    {

        if (addPoints == true)
        {
            if (timer < pointsTime)
            {
                timer++;
            }
            else
            {
                points++;
                score.text = points.ToString();
            }
        }

    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


}


