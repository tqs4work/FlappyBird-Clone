using UnityEngine;

public class FBPipe : MonoBehaviour
{
    public float speed;
    void Start()
    {
        
    }
    
    void Update()
    {
        if (Time.timeScale == 1f) transform.position += Vector3.left * 0.005f * speed;
        if (transform.position.x < -7 ) Destroy(gameObject);
    }
}
