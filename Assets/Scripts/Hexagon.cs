using UnityEngine.Tilemaps;
using UnityEngine;

public class Hexagon : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float Min = 0.5f;
    public float Max = 2.0f;
    Rigidbody2D rb;
    public float minSpeed = 50f;
    public float maxSpeed = 150f;
    void Start()
    {
       float RandomSize = Random.Range(Min, Max);
       transform.localScale = new Vector3(RandomSize, RandomSize, 1);
        rb = GetComponent<Rigidbody2D>();
        float randomSpeed = Random.Range(minSpeed, maxSpeed);
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        rb.AddForce(randomDirection * randomSpeed);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
