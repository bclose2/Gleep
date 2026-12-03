using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class FuelScript : MonoBehaviour
{

    public GameStateManager gameState;

    // variables for following the player/camera
    private Transform player;
    UnityEngine.Vector3 move = new UnityEngine.Vector3(0, 0, 0);



    //variables for changing sprite depending on fuel left

    public SpriteRenderer spriteRenderer;
    public GameObject rocket;

    public int fuelLeft;
    



    //sprites for different amounts of fuel
    public Sprite fuel0;
    public Sprite fuel1;
    public Sprite fuel2;
    public Sprite fuel3;
    public Sprite fuel4;
    public Sprite fuel5;
    public Sprite fuel6;
    public Sprite fuel7;
    public Sprite fuel8;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("rocket_0").transform;
        rocket = GameObject.Find("rocket_0");
        updateFuelIcon();
    }

    // Update is called once per frame
    void Update()
    {
        //follow player
        transform.position = new UnityEngine.Vector3(player.position.x - 8, player.position.y + 4, player.position.z - 5);

        updateFuelIcon();
       
    }

    void updateFuelIcon()
    {
         fuelLeft = gameState.fuelLeft;
        if (fuelLeft >= 70)
        {
            spriteRenderer.sprite = fuel8;
        }
        else if (fuelLeft > 60 & fuelLeft < 70)
        {
            spriteRenderer.sprite = fuel7;
        }
        else if (fuelLeft > 50 & fuelLeft < 60)
        {
            spriteRenderer.sprite = fuel6;
        }
        else if (fuelLeft > 40 & fuelLeft < 50)
        {
            spriteRenderer.sprite = fuel5;
        }
        else if (fuelLeft > 30 & fuelLeft < 40)
        {
            spriteRenderer.sprite = fuel4;
        }
        else if (fuelLeft > 20 & fuelLeft < 30)
        {
            spriteRenderer.sprite = fuel3;
        }
        else if (fuelLeft > 10 & fuelLeft < 20)
        {
            spriteRenderer.sprite = fuel2;
        }
        else if (fuelLeft > 0 & fuelLeft < 10)
        {
            spriteRenderer.sprite = fuel1;
        }
        else if (fuelLeft == 0)
        {
            spriteRenderer.sprite = fuel0;
        }
    }

}
