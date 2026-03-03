using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; // Required for reloading the scene

public class DoDontGameManager : MonoBehaviour
{
    public enum AnswerType { DO, DONT }

    [System.Serializable]
    public class QuestionElement
    {
        [TextArea(2, 4)]
        public string question;
        public AnswerType correctAnswer;
        public Sprite questionSprite;
    }

    [Header("Questions List")]
    public List<QuestionElement> questions = new List<QuestionElement>();

    [Header("UI Text References")]
    public TextMeshProUGUI tvQuestionText;
    public TextMeshProUGUI tvResultText;
    public TextMeshProUGUI tvRemainingText;

    [Header("Image Display Object")]
    public GameObject imageDisplayObject;
    public Vector3 targetScale = Vector3.one;

    [Header("Timer Settings")]
    public RectTransform progressBarMask;
    public float timeLimit = 15f;
    private float currentTime;
    private float maxMaskHeight;
    private bool timerActive = false;

    [Header("VFX & Particles")]
    public ParticleSystem successParticles; // Uncommented so you can use it

    [Header("Camera Shake Settings")]
    public float shakeAmount = 10f;
    public float camShakeIntensity = 0.2f;
    private Camera mainCamera;

    [Header("Animation Settings")]
    public float animationTime = 0.5f;

    private int currentIndex = 0;
    private bool isAwaitingAnswer = true;
    private Vector3 originalCamPos;

    void Awake()
    {
        // Activate displays for multi-monitor setup
        for (int i = 0; i < Display.displays.Length; i++)
        {
            Display.displays[i].Activate();
        }

        if (mainCamera == null) mainCamera = Camera.main;
        originalCamPos = mainCamera.transform.localPosition;

        if (progressBarMask != null)
            maxMaskHeight = progressBarMask.sizeDelta.y;
    }

    void Start()
    {
        ShuffleQuestions();
        UpdateRemainingText();
        ShowQuestion();
    }

    void Update()
    {
        if (timerActive && isAwaitingAnswer)
        {
            if (currentTime > 0)
            {
                currentTime -= Time.deltaTime;
                UpdateProgressBar();
            }
            else
            {
                timerActive = false;
                currentTime = 0;
                UpdateProgressBar();

                AnswerType wrongAnswer = (questions[currentIndex].correctAnswer == AnswerType.DO) ? AnswerType.DONT : AnswerType.DO;
                SubmitAnswer(wrongAnswer);
            }
        }
    }

    void UpdateProgressBar()
    {
        if (progressBarMask == null) return;
        float ratio = Mathf.Clamp01(currentTime / timeLimit);
        progressBarMask.sizeDelta = new Vector2(progressBarMask.sizeDelta.x, maxMaskHeight * ratio);
    }

    void UpdateRemainingText()
    {
        if (tvRemainingText != null)
        {
            int remaining = questions.Count - currentIndex;
            tvRemainingText.text = $"QUESTIONS LEFT: {remaining}";

            tvRemainingText.transform.localScale = Vector3.one;
            LeanTween.scale(tvRemainingText.gameObject, Vector3.one * 1.2f, 0.2f).setEasePunch();
        }
    }

    void ShuffleQuestions()
    {
        for (int i = 0; i < questions.Count; i++)
        {
            int randomIndex = Random.Range(i, questions.Count);
            var temp = questions[i];
            questions[i] = questions[randomIndex];
            questions[randomIndex] = temp;
        }
    }

    void ShowQuestion()
    {
        if (currentIndex >= questions.Count)
        {
            HandleGameCompletion();
            return;
        }

        currentTime = timeLimit;
        timerActive = true;
        UpdateProgressBar();

        Image img = imageDisplayObject.GetComponent<Image>();
        img.color = Color.white;
        img.sprite = questions[currentIndex].questionSprite;

        tvQuestionText.text = questions[currentIndex].question;
        tvResultText.text = "WAITING FOR ANSWER...";

        imageDisplayObject.transform.localScale = Vector3.zero;
        LeanTween.scale(imageDisplayObject, targetScale, animationTime).setEase(LeanTweenType.easeOutBack);

        isAwaitingAnswer = true;
    }

    void HandleGameCompletion()
    {
        timerActive = false;
        tvQuestionText.text = "ALL QUESTIONS COMPLETED!";
        tvResultText.text = "GREAT JOB!";
        if (tvRemainingText != null) tvRemainingText.text = "";
        imageDisplayObject.SetActive(false);

        // Start the 5-second restart countdown
        StartCoroutine(RestartCountdown());
    }

    System.Collections.IEnumerator RestartCountdown()
    {
        float waitTime = 5f;
        while (waitTime > 0)
        {
            tvResultText.text = $"RESTARTING IN {Mathf.Ceil(waitTime)}...";
            yield return new WaitForSeconds(1f);
            waitTime--;
        }

        // Reloads the currently active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void UserSelectedDo() { if (isAwaitingAnswer) SubmitAnswer(AnswerType.DO); }
    public void UserSelectedDont() { if (isAwaitingAnswer) SubmitAnswer(AnswerType.DONT); }

    private void SubmitAnswer(AnswerType selectedAnswer)
    {
        isAwaitingAnswer = false;
        timerActive = false;

        bool isCorrect = selectedAnswer == questions[currentIndex].correctAnswer;
        tvResultText.text = isCorrect ? " CORRECT " : " WRONG ";

        if (isCorrect)
        {
            if (successParticles != null) successParticles.Play();

            RectTransform rt = imageDisplayObject.GetComponent<RectTransform>();
            float startY = rt.anchoredPosition.y;
            LeanTween.moveY(rt, startY + 60f, 0.15f).setLoopPingPong(1).setEaseOutQuad();
        }
        else
        {
            DoCameraShake();

            RectTransform rt = imageDisplayObject.GetComponent<RectTransform>();
            float currentX = rt.anchoredPosition.x;
            LeanTween.moveX(rt, currentX + shakeAmount, 0.05f).setLoopPingPong(3);

            Image img = imageDisplayObject.GetComponent<Image>();
            LeanTween.value(imageDisplayObject, Color.white, Color.red, 0.2f)
                .setOnUpdate((Color val) => img.color = val)
                .setLoopPingPong(1);
        }

        Invoke(nameof(NextQuestion), 1.5f);
    }

    void DoCameraShake()
    {
        LeanTween.cancel(mainCamera.gameObject);
        mainCamera.transform.localPosition = originalCamPos;
        LeanTween.moveLocalX(mainCamera.gameObject, originalCamPos.x + camShakeIntensity, 0.05f)
            .setLoopPingPong(2)
            .setOnComplete(() => mainCamera.transform.localPosition = originalCamPos);
    }

    void NextQuestion()
    {
        LeanTween.scale(imageDisplayObject, Vector3.zero, 0.3f)
            .setEase(LeanTweenType.easeInBack)
            .setOnComplete(() => {
                currentIndex++;
                UpdateRemainingText();
                ShowQuestion();
            });
    }
}