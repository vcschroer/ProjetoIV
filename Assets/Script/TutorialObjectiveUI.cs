using System.Collections;
using UnityEngine;
using TMPro;

public class TutorialObjectiveUI : MonoBehaviour
{
    public static TutorialObjectiveUI Instance { get; private set; }

    [Header("Configuração do Tutorial")]
    public bool isTutorialLevel = true;
    [TextArea(2, 5)]
    public string objectiveMessage = "Clique nos blocos de areia para mover os piratas até o X!";

    [Header("Referências da UI")]
    public GameObject objectiveContainer;
    public TMP_Text objectiveText;
    public float fadeInDuration = 0.45f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SetupCanvasGroup();
        ApplyObjectiveText();
        HideImmediate();
    }

    private void SetupCanvasGroup()
    {
        if (objectiveContainer == null && objectiveText != null)
        {
            objectiveContainer = objectiveText.gameObject;
        }

        if (objectiveContainer != null)
        {
            canvasGroup = objectiveContainer.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = objectiveContainer.AddComponent<CanvasGroup>();
            }
        }
    }

    private void ApplyObjectiveText()
    {
        if (objectiveText != null && !string.IsNullOrWhiteSpace(objectiveMessage))
        {
            objectiveText.text = objectiveMessage;
        }
    }

    public void HideImmediate()
    {
        SetupCanvasGroup();

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public Coroutine ShowTutorialObjective()
    {
        return StartCoroutine(FadeInRoutine());
    }

    private IEnumerator FadeInRoutine()
    {
        if (!isTutorialLevel)
            yield break;

        SetupCanvasGroup();
        ApplyObjectiveText();

        if (objectiveContainer != null && !objectiveContainer.activeSelf)
        {
            objectiveContainer.SetActive(true);
        }

        if (canvasGroup == null)
            yield break;

        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fadeInDuration));
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 1f, t);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }
}