using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Include UI namespace for working with Canvas
using TMPro;

public class FishingMiniGame : MonoBehaviour
{
    [SerializeField] RectTransform topPivot;
    [SerializeField] RectTransform bottomPivot;

    [SerializeField] RectTransform fish;

    float fishPosition;
    float fishDestination;

    float fishTimer;
    [SerializeField] float timerMultiplicator = 3f;

    float fishSpeed;
    [SerializeField] float smoothMotion = 1f;

    [SerializeField] RectTransform hook;
    float hookPosition;
    [SerializeField] float hookSize = 0.25f;
    [SerializeField] float hookPower = 0.5f;
    float hookProgress;
    float hookPullVelocity;
    [SerializeField] float hookPullPower = 0.0075f;
    [SerializeField] float hookGravityPower = 0.00375f;
    [SerializeField] float hookProgressDegradationPower = 0.25f;

    [SerializeField] Image hookImage;

    [SerializeField] RectTransform progressBarContainer;

    bool pause = true; // Initially paused

    [SerializeField] float failTimer = 10f;

    [SerializeField] Button startButton;
    [SerializeField] Button restartButton;

    [SerializeField] TextMeshProUGUI youWin;
    [SerializeField] TextMeshProUGUI youLose;

    void Start()
    {
        fishPosition = 0.5f; // Initialize fish position to the middle
        fish.anchoredPosition = Vector2.Lerp(bottomPivot.anchoredPosition, topPivot.anchoredPosition, fishPosition);
        Resize();
    }

    void Update()
    {
        if (pause) { return; }

        Fish();
        Hook();
        ProgressCheck();
    }

    private void Resize()
    {
        Vector2 topPosition = topPivot.anchoredPosition;
        Vector2 bottomPosition = bottomPivot.anchoredPosition;
        float distance = Vector2.Distance(topPosition, bottomPosition);

        Vector2 sizeDelta = hook.sizeDelta;
        sizeDelta.y = distance * hookSize * 0.2f;
        hook.sizeDelta = sizeDelta;

        Debug.Log($"Hook Size: {hook.sizeDelta.y}, Distance: {distance}, Top: {topPosition}, Bottom: {bottomPosition}");
    }

    private void ProgressCheck()
    {
        Vector2 ls = progressBarContainer.localScale;
        ls.y = hookProgress;
        progressBarContainer.localScale = ls;

        float min = hookPosition - hookSize / 2;
        float max = hookPosition + hookSize / 2;

        if (min < fishPosition && fishPosition < max)
        {
            hookProgress += hookPower * Time.deltaTime;
        }
        else
        {
            hookProgress -= hookProgressDegradationPower * Time.deltaTime;

            failTimer -= Time.deltaTime;
            if (failTimer < 0f)
            {
                Lose();
            }
        }

        if (hookProgress >= 1f)
        {
            Win();
        }

        hookProgress = Mathf.Clamp(hookProgress, 0f, 1f);
    }

    void Win()
    {
        restartButton.gameObject.SetActive(true);
        youWin.gameObject.SetActive(true);
        pause = true;
        Debug.Log("Win");
    }

    private void Lose()
    {
        restartButton.gameObject.SetActive(true);
        youLose.gameObject.SetActive(true);
        pause = true;
        Debug.Log("Lose");
    }

    void Hook()
    {
        if (Input.GetMouseButton(0))
        {
            hookPullVelocity += hookPullPower * Time.deltaTime;
        }
        hookPullVelocity -= hookGravityPower * Time.deltaTime;

        hookPosition += hookPullVelocity;

        if (hookPosition - hookSize / 2 <= 0f && hookPullVelocity < 0f)
        {
            hookPullVelocity = 0f;
        }
        if (hookPosition + hookSize / 2 >= 1f && hookPullVelocity > 0f)
        {
            hookPullVelocity = 0f;
        }

        hookPosition = Mathf.Clamp(hookPosition, hookSize / 2, 1 - hookSize / 2);
        hook.anchoredPosition = Vector2.Lerp(bottomPivot.anchoredPosition, topPivot.anchoredPosition, hookPosition);
    }

    void Fish()
    {
        fishTimer -= Time.deltaTime;
        if (fishTimer < 0f)
        {
            fishTimer = UnityEngine.Random.value * timerMultiplicator;

            fishDestination = UnityEngine.Random.value;
        }

        fishPosition = Mathf.SmoothDamp(fishPosition, fishDestination, ref fishSpeed, smoothMotion);
        fish.anchoredPosition = Vector2.Lerp(bottomPivot.anchoredPosition, topPivot.anchoredPosition, fishPosition);
    }

    // Public method to start the game
    public void StartGame()
    {
        failTimer = 10f;
        hookPosition = 0f;
        fishPosition = 0.5f;
        hookPullVelocity = 0f;
        hookProgress = 0f;
        fish.anchoredPosition = Vector2.Lerp(bottomPivot.anchoredPosition, topPivot.anchoredPosition, fishPosition);

        pause = false;
        Debug.Log("Game Started");
        startButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        youWin.gameObject.SetActive(false);
        youLose.gameObject.SetActive(false);
    }
}
