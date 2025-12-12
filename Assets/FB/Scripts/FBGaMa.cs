using UnityEngine;

public class FBGaMa : MonoBehaviour
{    
    public GameObject pipePrefabs;        
    GameObject ps;
    float timer;
    float pipeSpeed = 2f;
    void Start()
    {        
        InvokeRepeating("SpawnPipe", 0, 3f);
        timer = Time.time;
    }
    
    void Update()
    {
        if (Time.time >= timer + 5f) Upgrade();
    }

    void Upgrade()
    {
        timer = Time.time;        
        pipeSpeed += 0.5f;        
    }

    void SpawnPipe()
    {        
        ps = Instantiate(pipePrefabs, new Vector3(3,Random.Range(-1.4f,1.4f)), Quaternion.identity);        
        ps.GetComponent<FBPipe>().speed += pipeSpeed;
    }

}
