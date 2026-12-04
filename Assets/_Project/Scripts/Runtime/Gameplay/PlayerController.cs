using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private InputAction moveAction;
    private int score = 0;
    public TextMeshProUGUI scoreText;

    //public TextMeshProUGUI winText;
    public GameObject winPanel;
    public int targetScore = 4;

    public AudioClip 收集音效;
    public AudioClip Win音效;
    public AudioClip Win人聲音效;
    
    //私有變數
    private bool isGameWin = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    private void Start()
    {
        UpdateScoreUI();
        winPanel.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        if (isGameWin == false)
        {
            Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);
            
                    rb.AddForce(movement * speed);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PickUp"))
        {
            //遊戲更新
            UpdateScoreUI();      //更新畫面
            CheckWinCondition();  //確認結束調整

            other.gameObject.SetActive(false);  //銷毀物件
        }
    }

    private void UpdateScoreUI()
    {
        if (isGameWin == false)  // 尚未 win (false)
        {
            score++; 
            GameDB.Audio.Play(收集音效); 
            scoreText.text = "Score: " + score;
        }
    }
     
    private void CheckWinCondition()
    {
        //如果已經Win，就跳過
        if (isGameWin)
        {
            return;  //跳過，下面不執行
        }
        
        if (score == targetScore)
        {
            isGameWin = true;
            GameDB.Audio.Play(Win音效);
            GameDB.Audio.Play(Win人聲音效);
            winPanel.gameObject.SetActive(true);
        }
    }
}