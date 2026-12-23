using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private TMP_Text statusText;
    [SerializeField] private float timeLimit = 60f;

    private float timeLeft;
    private bool hasPackage;
    private bool finished;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        timeLeft = timeLimit;
        UpdateStatus();
    }

    private void Update()
    {
        if (finished)
            return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            Finish("Time's up! Press Play to try again.");
            return;
        }

        UpdateStatus();
    }

    public void CollectPackage()
    {
        hasPackage = true;
        UpdateStatus();
    }

    public void TryDeliver()
    {
        if (hasPackage)
            Finish("Package delivered!");
        else
            UpdateStatus("Find the package first!");
    }

    private void UpdateStatus(string message = "")
    {
        if (statusText == null || finished)
            return;

        string objective = message != ""
            ? message
            : hasPackage ? "Deliver the package!" : "Find the package!";

        statusText.text = objective + "\nTime: " + Mathf.CeilToInt(timeLeft);
    }

    private void Finish(string message)
    {
        finished = true;

        if (statusText != null)
            statusText.text = message;
    }
}