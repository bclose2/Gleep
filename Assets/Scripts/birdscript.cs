using UnityEngine;

public class birdscript : MonoBehaviour
{

     public GameStateManager gameState;
    public int movespeed = -5;
    public int deleteBoostX = -15;
    Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameState = GameObject.FindGameObjectWithTag("gameState").GetComponent<GameStateManager>();
        anim = this.GetComponent<Animator>();
        anim.SetBool ("Flying", true);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + new Vector3(movespeed, 0, 0) * Time.deltaTime;
        if (transform.position.x < deleteBoostX)
        {
            Destroy(gameObject);
        }

        
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (gameState.playing == true)
        {
            if (collision.transform.gameObject.name == "rocket_0")
            {
                // if (!myPart.isPlaying)
                // {
                //     myPart.Play();
                // }
                gameState.fuelLeft += 20;
                Destroy(gameObject);
            }
        }
    }
}
