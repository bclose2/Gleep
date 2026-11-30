using UnityEngine;

public class backgroundScript : MonoBehaviour
{

    public float movespeed = 0.1f;

    public Renderer bgRenderer;
    public GameStateManager gameState;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (gameState.playing == true)
        {
            movespeed = 0.2f;
        }
        else
        {
            movespeed = 0.1f;
        }
        bgRenderer.material.mainTextureOffset += new Vector2(movespeed * Time.deltaTime, 0);
    }
}
