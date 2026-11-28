using JetBrains.Annotations;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{

    
    public int fuelLeft = 50;
    public RocketScript rocketScript;
    public FuelScript fuelScript;
    public KeyCode up;

    public void fuel()
    {
        
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (fuelLeft == 0)//and rocket is touching ground 
        {
            //game over
        }
    }
}
