using System.Collections;
using TMPro;
using UnityEngine;

public class AchievementPopup : MonoBehaviour
{
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private int[] thresholds = { 5, 25, 50 };
    [SerializeField] private float displayDuration = 2f;
    [SerializeField] private float scaleInDuration = 0.25f;
    [SerializeField] private float startScale = 0.2f;

    private bool[] triggered;
    private Coroutine activeRoutine;

    private void Start()
    {
        triggered = new bool[thresholds.Length];
        if (popupPanel != null)
        {
            popupPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            return;
        }

        int count = GameManager.Instance.DucklingCount;
        for (int i = 0; i < thresholds.Length; i++)
        {
            if (!triggered[i] && count >= thresholds[i])
            {
                triggered[i] = true;
                ShowPopup(thresholds[i]);
            }
        }
    }

    private void ShowPopup(int threshold)
    {
        if (popupPanel == null || popupText == null)
        {
            return;
        }

        if (activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
        }

        popupText.text = $"Achievement: {threshold} ducklings!";
        activeRoutine = StartCoroutine(AnimatePopup());
    }

    private IEnumerator AnimatePopup()
    {
        popupPanel.SetActive(true);
        Transform panelTransform = popupPanel.transform;
        Vector3 fromScale = Vector3.one * startScale;
        Vector3 toScale = Vector3.one;
        panelTransform.localScale = fromScale;

        float elapsed = 0f;
        while (elapsed < scaleInDuration)
        {
            elapsed += Time.deltaTime;
            float t = scaleInDuration > 0f ? Mathf.Clamp01(elapsed / scaleInDuration) : 1f;
            panelTransform.localScale = Vector3.Lerp(fromScale, toScale, t);
            yield return null;
        }

        panelTransform.localScale = toScale;
        yield return new WaitForSeconds(displayDuration);

        popupPanel.SetActive(false);
        activeRoutine = null;
    }
}
