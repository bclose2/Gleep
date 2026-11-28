using UnityEngine;

public class boostScript : MonoBehaviour
{

    public GameStateManager gameState;
    public int movespeed = -5;
    public int deleteBoostX = -15;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + new Vector3 (movespeed, 0, 0) * Time.deltaTime;
        if (transform.position.x < deleteBoostX)
        {
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        //if its the rocket
        //add fuel
    }
}