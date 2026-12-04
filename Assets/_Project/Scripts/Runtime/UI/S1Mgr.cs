using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
public class S1Mgr : MonoBehaviour
{
    public Button btnMain;
    public Button btnRestert;
    public Button btnBackToMenu;
    
    public TextMeshProUGUI scoreText;
    
    public GameObject winPanel;


     
     
    void Start()
    {
        btnMain.onClick.AddListener(OnMainClick);
        btnRestert.onClick.AddListener(OnBtnRestertClick);
        btnBackToMenu.onClick.AddListener(OnMainClick);
        
        winPanel.gameObject.SetActive(false); //關閉結束畫面面板
        GameDB.CurrentScore = 0; //清空目前分數
        GameDB.isGameOver = false; //設定遊戲尚未結束
    }


    void Update()
    {
        if (GameDB.isGameOver == false)
        {
            scoreText.text = "Score: " + GameDB.CurrentScore;
        }
        
        winPanel.gameObject.SetActive(GameDB.isGameOver);
    }
     
    private void OnBtnRestertClick() 
    {
        SceneManager.LoadScene("S1");
    }

    private void OnMainClick()
    {
        SceneManager.LoadScene("S0");
    }
}