using UnityEngine;
using UnityEngine.UI;

public class StartMenuManager : MonoBehaviour
{
    [Header("Canvas References")]
    public GameObject startMenuCanvas;
    public GameObject quizCanvas;
    public GameObject DoButtonCanvas;
    public GameObject startPanel;

    [Header("Game Manager")]
    public DoDontGameManager gameManager;

    void Start()
    {
        // Setup initial state: Start Menu ON, Quiz OFF
        if (quizCanvas != null) quizCanvas.SetActive(false);
        if (startMenuCanvas != null) startMenuCanvas.SetActive(true);

        // Ensure the game logic isn't running yet
        if (gameManager != null) gameManager.enabled = false;
    }

    public void OnStartButtonClick()
    {
        // Animation: Scale the menu down slightly before switching
        LeanTween.scale(startMenuCanvas.GetComponent<RectTransform>(), Vector3.one * 0.9f, 0.2f)
            .setEase(LeanTweenType.easeInBack)
            .setOnComplete(() => {
                startMenuCanvas.SetActive(false);
                StartQuiz();
            });
    }

    void StartQuiz()
    {
        if (quizCanvas != null) quizCanvas.SetActive(true);
        if(DoButtonCanvas!= null) DoButtonCanvas.SetActive(true);
        startPanel.SetActive(false);

        if (gameManager != null)
        {
            gameManager.enabled = true;
            // The GameManager's Start() will now take over
        }
    }
}