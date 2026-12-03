using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using JetBrains.Annotations;
using UnityEngine;

public class RocketScript : MonoBehaviour
{

    public GameStateManager gameState;

    //public KeyCode left;
    //public KeyCode right;
    public KeyCode up;

    public float moveSpeed = 2f;
    public float rotationSpeed = 50f;
    public int fuelLeft;

    

    public Rigidbody2D myRigid;
    public ParticleSystem myPart;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myPart = GameObject.Find("Engine").GetComponent<ParticleSystem>();
        myRigid = this.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (this.transform.position.y > 81)
        {
            transform.position = new Vector3(0,80,0);
        }

        if (this.transform.position.y < -2.3)
        {
            transform.position = new Vector3(0,-2,0);
        }
    }

    void FixedUpdate()
    {
        if (Input.GetKey(up))
        {
            if (gameState.fuelLeft > 0)
                {
                    if (!myPart.isPlaying)
                    {
                        myPart.Play();    
                    }
                    myRigid.AddForce(new Vector3(0, 1, 0)* moveSpeed, ForceMode2D.Impulse);
                    gameState.fuelLeft--;
                }
        }
        else
        {
            myPart.Stop();
        }
    }
}