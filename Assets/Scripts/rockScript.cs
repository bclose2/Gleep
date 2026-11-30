using Unity.VisualScripting;
using UnityEngine;

public class rockScript : MonoBehaviour
{

    public GameStateManager gameState;

    void OnTriggerExit2D()
    {
        gameState.playing=true;
        Destroy (gameObject);
    } 

}
