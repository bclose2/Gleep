using UnityEngine;

public class spawnBoostScript : MonoBehaviour
{

    public GameObject boost;
    public float timer = 0;
    public float spawnRate = 6;

    public float maxHeight = 85;
    public float minHeight = -2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            Instantiate(boost, new Vector3(transform.position.x, Random.Range(minHeight, maxHeight), 0), transform.rotation);
            timer=0;
        }
    }
}
