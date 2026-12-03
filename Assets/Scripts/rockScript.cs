using Unity.VisualScripting;
using UnityEngine;

public class rockScript : MonoBehaviour
{

    public GameStateManager gameState;

    void OnTriggerExit2D()
    {
        //if (gameObject.name == "rocket_0")
        //{
            gameState.playing = true;
            Destroy(gameObject);
        //}
    }

}
