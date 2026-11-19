using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

public class CameraScript : MonoBehaviour
{
    private Transform player;

    UnityEngine.Vector3 move = new UnityEngine.Vector3(0,0,0);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find ("rocket_0").transform;
    }

    // Update is called once per frame
    void Update()
    {
       transform.position = new UnityEngine.Vector3 (player.position.x, player.position.y, player.position.z-10);
    }
}
