using UnityEngine;
using TMPro; 

public class GameManager : MonoBehaviour
{
   
    public TextMeshProUGUI gameOverText;

    void Start()
    {
    
        gameOverText.gameObject.SetActive(false);
    }

  
    public void TriggerGameOver()
    {
       
        gameOverText.gameObject.SetActive(true);

       
         Time.timeScale = 0f; 
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.G))
        {
            TriggerGameOver();
        }
    }

}