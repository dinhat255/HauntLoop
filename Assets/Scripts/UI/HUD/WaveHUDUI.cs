using TMPro;
using UnityEngine;

public class WaveHUDUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyManager enemyManager;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI waveText;

    [Header("Transition")]
    [SerializeField] private float moveOutDuration = 0.25f;
    [SerializeField] private float countDuration = 0.25f;
    [SerializeField] private float moveBackDuration = 0.25f;
    [SerializeField] private float scaleMultiplier = 1.8f;

    private RectTransform waveRect;
    private RectTransform waveParentRect;
    private Vector2 waveStartAnchoredPos;
    private Vector3 waveStartScale = Vector3.one;
    private Coroutine transitionRoutine;
    private int displayedWave = 1;

    private void Awake()
    {
        ResolveReferences();
        CacheLayout();
    }

    private void OnEnable()
    {
        ResolveReferences();

        if (enemyManager != null)
        {
            enemyManager.WaveChanged += RefreshWave;
        }
    }

    private void Start()
    {
        displayedWave = enemyManager != null ? enemyManager.currentWave : 1;
        RefreshWaveText();
    }

    private void OnDisable()
    {
        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
            transitionRoutine = null;
            ResetWaveTransform();
        }

        if (enemyManager != null)
        {
            enemyManager.WaveChanged -= RefreshWave;
            enemyManager.SetSpawnPaused(false);
        }
    }

    private void ResolveReferences()
    {
        if (enemyManager == null)
        {
            enemyManager = FindFirstObjectByType<EnemyManager>();
        }

        if (waveText == null)
        {
            waveText = GetComponent<TextMeshProUGUI>();
        }
    }

    private void CacheLayout()
    {
        if (waveText == null)
        {
            return;
        }

        waveRect = waveText.rectTransform;
        waveParentRect = waveRect.parent as RectTransform;
        waveStartAnchoredPos = waveRect.anchoredPosition;
        waveStartScale = waveRect.localScale;
    }

    private void RefreshWave(int wave)
    {
        if (waveText == null || waveRect == null)
        {
            displayedWave = wave;
            RefreshWaveText();
            return;
        }

        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
            ResetWaveTransform();
        }

        transitionRoutine = StartCoroutine(WaveTransitionRoutine(displayedWave, wave));
    }

    private void RefreshWaveText()
    {
        if (waveText != null)
        {
            waveText.text = "WAVE " + displayedWave;
        }
    }

    private void ResetWaveTransform()
    {
        if (waveRect == null)
        {
            return;
        }

        waveRect.anchoredPosition = waveStartAnchoredPos;
        waveRect.localScale = waveStartScale;
    }

    private System.Collections.IEnumerator WaveTransitionRoutine(int fromWave, int toWave)
    {
        if (enemyManager != null)
        {
            enemyManager.SetSpawnPaused(true);
        }

        Vector2 centerAnchoredPos = Vector2.zero;
        if (waveParentRect != null)
        {
            Camera uiCam = null;
            Canvas canvas = waveText.canvas;
            if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                uiCam = canvas.worldCamera;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                waveParentRect,
                new Vector2(Screen.width * 0.5f, Screen.height * 0.5f),
                uiCam,
                out centerAnchoredPos);
        }

        float outDuration = Mathf.Max(0.01f, moveOutDuration);
        float t = 0f;
        Vector3 targetScale = waveStartScale * Mathf.Max(1f, scaleMultiplier);

        while (t < outDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / outDuration);
            waveRect.anchoredPosition = Vector2.Lerp(waveStartAnchoredPos, centerAnchoredPos, k);
            waveRect.localScale = Vector3.Lerp(waveStartScale, targetScale, k);
            waveText.text = "WAVE " + fromWave;
            yield return null;
        }

        float holdDuration = Mathf.Max(0.01f, countDuration);
        t = 0f;
        while (t < holdDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / holdDuration);
            int current = Mathf.RoundToInt(Mathf.Lerp(fromWave, toWave, k));
            waveText.text = "WAVE " + current;
            waveRect.anchoredPosition = centerAnchoredPos;
            waveRect.localScale = targetScale;
            yield return null;
        }

        float backDuration = Mathf.Max(0.01f, moveBackDuration);
        t = 0f;
        while (t < backDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / backDuration);
            waveRect.anchoredPosition = Vector2.Lerp(centerAnchoredPos, waveStartAnchoredPos, k);
            waveRect.localScale = Vector3.Lerp(targetScale, waveStartScale, k);
            waveText.text = "WAVE " + toWave;
            yield return null;
        }

        displayedWave = toWave;
        ResetWaveTransform();
        RefreshWaveText();
        transitionRoutine = null;

        if (enemyManager != null)
        {
            enemyManager.SetSpawnPaused(false);
        }
    }
}
