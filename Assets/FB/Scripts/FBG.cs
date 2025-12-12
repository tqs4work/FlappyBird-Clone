using UnityEngine;

public class FBG : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 1f) transform.position += Vector3.left * 0.005f * 2f;
        if(transform.position.x < -8.5f) transform.position = new Vector3(11, transform.position.y, transform.position.z);
    }
}
