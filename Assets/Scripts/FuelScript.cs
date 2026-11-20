using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class FuelScript : MonoBehaviour
{

    private GameObject rocket_0;
    private SpriteRenderer spriteRenderer;

    private Sprite fuel0;
    private Sprite fuel1;
    private Sprite fuel2;
    private Sprite fuel3;
    private Sprite fuel4;
    private Sprite fuel5;
    private Sprite fuel6;
    private Sprite fuel7;
    private Sprite fuel8;


    private int fuelLeft;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        fuelLeft = rocket_0.GetComponent<int>();
        if (fuelLeft <= 70)
        {
            spriteRenderer.sprite = fuel8;
        }
        else if (fuelLeft > 60)
        {
            spriteRenderer.sprite = fuel7;
        }
        else if (fuelLeft > 50)
        {
            spriteRenderer.sprite = fuel6;
        }
        else if (fuelLeft > 40)
        {
            spriteRenderer.sprite = fuel5;
        }
        else if (fuelLeft > 30)
        {
            spriteRenderer.sprite = fuel4;
        }
        else if (fuelLeft > 20)
        {
            spriteRenderer.sprite = fuel3;
        }
        else if (fuelLeft > 10)
        {
            spriteRenderer.sprite = fuel2;
        }
        else if (fuelLeft > 0)
        {
            spriteRenderer.sprite = fuel1;
        }
        else if (fuelLeft == 0)
        {
            spriteRenderer.sprite = fuel0;
        }
    }
}
