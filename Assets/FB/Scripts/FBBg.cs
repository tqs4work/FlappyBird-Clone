using UnityEngine;

public class FBBg : MonoBehaviour
{
    float moveSpeed = 2;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale == 1f) transform.position += Vector3.left * moveSpeed * 0.005f;

        if (transform.position.x < -7.5) transform.position = new Vector3(8, 0, 0);
    }
}
