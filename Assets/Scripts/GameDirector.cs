using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    [Header("Gameplay")]
    public CatchColor targetColor = CatchColor.Green;
    [SerializeField] int correctPoints = 5;
    [SerializeField] int wrongPoints = -2;
    [SerializeField] float timeLimit = 60f;

    [Header("UI")]
    [SerializeField] TMP_Text txtScore;
    [SerializeField] TMP_Text txtTimer;
    [SerializeField] TMP_Text txtTarget;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TMP_Text txtFinalScore;



    int score = 0;
    float timeLeft;
    bool isOver; // flag 3shan ne3raf el game 5eles wla la2

    public static GameDirector I { get; private set; } // link

void Awake()
    {
        I = this; // n5ally el instance deh ely tetsta3mel fy kaza mkan fel project
        targetColor = (CatchColor)Random.Range(0, 3); // y5tar loon target random kol marra
        timeLeft = timeLimit; // ybda2 el timer bel time ely et7aded
        if (gameOverPanel) gameOverPanel.SetActive(false); // y5afy el panel 
        UpdateUI(); // yupdate el texts fel UI
    }

    void Update()
    {
        if (isOver) return;
        timeLeft -= Time.deltaTime; // timer by2l bl wa2t
        if (timeLeft <= 0f)  
        {
            timeLeft = 0f;
            EndGame(); // 5ls el game
        }
        UpdateUI();

       
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool paused = Time.timeScale < 1f; // y pause lw b zero
            Time.timeScale = paused ? 1f : 0f;
            if (gameOverPanel) gameOverPanel.SetActive(!paused); // show panel 
        }
    }

    void UpdateUI()
    {
        if (txtScore) txtScore.text = $"Score: {score}"; // update score text
        if (txtTimer) txtTimer.text = $"Time: {Mathf.CeilToInt(timeLeft)}"; // update timer text
        if (txtTarget) txtTarget.text = $"Target: {targetColor}";// update target color text
    }

    public void HandleCollect(Collectible c)
    {
        if (isOver) return;

        bool correct = (c.MyColor == targetColor); // yshof el loon sa7 wla la2
        score += correct ? correctPoints : wrongPoints; // yzeed aw ye2el el score b7asab el sa7 aw el ghalat

        UpdateUI();
    }

    void EndGame()
{
    Debug.Log("EndGame() fired");   // TEMP
    isOver = true;
    if (gameOverPanel)
    {
        gameOverPanel.SetActive(true); // game ends
        if (txtFinalScore) txtFinalScore.text = $"Final Score: {score}"; // show final scor
    }
    Time.timeScale = 0f;
}


    public void Retry()
    {
        Time.timeScale = 1f; // y reset el time
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // y reload el scene
    }

    
    public void PlayerCaught()
{
    if (isOver) return;   
    EndGame();
}


}
