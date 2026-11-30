using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuCreditsController : MonoBehaviour
{
    [Header("Painel Principal (que contém Menu + Créditos)")]
    public RectTransform mainPanel;
    public float creditsOffsetX = 1920f;
    public float panelSlideDuration = 0.85f;

    [Header("Rolagem dos Créditos (UI)")]
    public RectTransform creditsContent;
    public float scrollSpeed = 65f;
    public float startScrollY = -450f;
    public float endScrollY = 650f;
    public bool loopCredits = false;

    [Header("Botões")]
    public Button creditsButton;
    public Button backButton;

    private Vector2 menuPanelPosition;
    private Coroutine slideRoutine;
    private bool isCreditsOpen;
    private bool isScrolling;

    private void Awake()
    {
        if (mainPanel != null)
        {
            menuPanelPosition = mainPanel.anchoredPosition;
        }

        ResetCreditsPosition();
    }

    private void Update()
    {
        if (!isScrolling || creditsContent == null)
            return;

        Vector2 pos = creditsContent.anchoredPosition;
        pos.y += scrollSpeed * Time.deltaTime;

        if (pos.y >= endScrollY)
        {
            if (loopCredits)
            {
                pos.y = startScrollY;
                creditsContent.anchoredPosition = pos;
            }
            else
            {
                pos.y = endScrollY;
                creditsContent.anchoredPosition = pos;
                CloseCredits();
            }
            return;
        }

        creditsContent.anchoredPosition = pos;
    }

    public void OpenCredits()
    {
        if (isCreditsOpen || mainPanel == null)
            return;

        isCreditsOpen = true;
        ResetCreditsPosition();

        if (slideRoutine != null)
            StopCoroutine(slideRoutine);

        Vector2 targetPos = new Vector2(menuPanelPosition.x + creditsOffsetX, menuPanelPosition.y);

        slideRoutine = StartCoroutine(SlidePanelRoutine(targetPos, startCreditsAfterMove: true));
    }

    public void CloseCredits()
    {
        if (!isCreditsOpen || mainPanel == null)
            return;

        isCreditsOpen = false;
        isScrolling = false;

        if (slideRoutine != null)
            StopCoroutine(slideRoutine);

        slideRoutine = StartCoroutine(SlidePanelRoutine(menuPanelPosition, startCreditsAfterMove: false));
    }

    private IEnumerator SlidePanelRoutine(Vector2 targetPos, bool startCreditsAfterMove)
    {
        SetButtonsInteractable(false);

        Vector2 startPos = mainPanel.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < panelSlideDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / panelSlideDuration));

            mainPanel.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);

            yield return null;
        }

        mainPanel.anchoredPosition = targetPos;

        SetButtonsInteractable(true);

        if (startCreditsAfterMove)
        {
            isScrolling = true;
        }
        else
        {
            ResetCreditsPosition();
        }

        slideRoutine = null;
    }

    private void ResetCreditsPosition()
    {
        if (creditsContent == null)
            return;

        Vector2 pos = creditsContent.anchoredPosition;
        pos.y = startScrollY;
        creditsContent.anchoredPosition = pos;
    }

    private void SetButtonsInteractable(bool state)
    {
        if (creditsButton != null)
            creditsButton.interactable = state;

        if (backButton != null)
            backButton.interactable = state;
    }
}