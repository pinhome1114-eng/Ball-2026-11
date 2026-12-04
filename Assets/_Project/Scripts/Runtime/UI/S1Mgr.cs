using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
public class S1Mgr : MonoBehaviour
{
    public Button btnMain;
    public Button btnRestert;
    public Button btnBackToMenu;
     
     
    void Start()
    {
        btnMain.onClick.AddListener(OnMainClick);
        btnRestert.onClick.AddListener(OnBtnRestertClick);
        btnBackToMenu.onClick.AddListener(OnMainClick);
    }


    void Update()
    {
         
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