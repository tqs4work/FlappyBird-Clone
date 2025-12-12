using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FBCava : MonoBehaviour
{    
    public int currentPoint = 0;
    public GameObject player;
    public Image[] image1;
    public Image[] image2;
    bool isPause;
    private void Start()
    {
        TogglePause();
    }
    void Update()
    {        
        ShowScore();        
        if (isPause)
        {
            transform.Find("PausePan").gameObject.SetActive(true);
        }
        else
        {
            transform.Find("PausePan").gameObject.SetActive(false);
        }

        if(Input.GetKeyDown(KeyCode.Escape)) TogglePause();

        if(isPause && Input.GetMouseButton(0)) TogglePause();
    }

    void ShowScore()
    {
        for (int i = 0; i < 10; i++)
        {
            image1[i].enabled = (i == currentPoint / 10);
            image2[i].enabled = (i == currentPoint % 10);
        }
    }
    public void Restart()
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene("Flappy Bird");
    }    
    public void TogglePause()
    {
        if (!player.GetComponent<FBPlayer>().isDead)
        {
            isPause = !isPause;
            Time.timeScale = (isPause) ? 0 : 1;
        }
    }

}
