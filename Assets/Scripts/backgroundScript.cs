using UnityEngine;

public class backgroundScript : MonoBehaviour
{

    public float movespeed = -5;

    public Renderer bgRenderer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bgRenderer.material.mainTextureOffset+= new Vector2(movespeed*Time.deltaTime, 0);
    }
}
