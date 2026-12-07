using JetBrains.Annotations;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class GMFPS : MonoBehaviour
{
    private bool isCleared = false;
    public static GMFPS instance;

    public int enemyAmount = 2;

    [SerializeField] PmFPS pm;
    [SerializeField] PlayerShoot ps;

    [SerializeField] PlayableDirector clearedTimeline;

    [SerializeField] TextMeshProUGUI enemyCount;

    [SerializeField] GameObject endUI;
    
    [SerializeField] SetEndText endText;

    [Header("Clear Slow Motion")]
    [SerializeField] float slowDownDuration = 2f;     // real seconds
    [SerializeField] AnimationCurve slowCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    [SerializeField] string nextSceneName;
    private void Awake()
    {   
        Time.timeScale = 0f;
        instance = this;
    }

    public void GameStart()
    {
        enemyCount.text = "x"+enemyAmount.ToString();
        SingleTonTimer._inst.ResumeTimer();
    }

    public void EnemyKilled()
    {
        --enemyAmount;
        enemyCount.text = "x" + enemyAmount.ToString();
        if(enemyAmount <= 0)
        {
            SingleTonTimer._inst.PauseTimer();
            SingleTonTimer._inst.AddTotalTime();
            StartCoroutine(SlowDown("Å¬¸®¾î"));
        }
    }

    bool isSlowingDown = false;
    float baseFixedDelta;

    public IEnumerator SlowDown(string endText = null)
    {
        if (isSlowingDown) yield break;
        isSlowingDown = true;
        baseFixedDelta = Time.fixedDeltaTime;   // normally 0.02

        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / slowDownDuration;
            Time.timeScale = slowCurve.Evaluate(Mathf.Clamp01(t));

            // keep ~50 physics steps per REAL second ¡æ smooth Rigidbodies
            Time.fixedDeltaTime = baseFixedDelta * Mathf.Max(Time.timeScale, 0.01f);

            yield return null;
        }

        Time.timeScale = 0f;
        Time.fixedDeltaTime = baseFixedDelta;   // restore for the next scene
        isCleared = true;
        endUI.SetActive(true);
        this.endText.SetText(endText);
        clearedTimeline.Play();
        SetCanPlay(false);
    }

    public void SetCanPlay(bool enabled)
    {
        pm.canMove = enabled;
        ps.canMove = enabled;
        CamFPS._Inst.canMove = enabled;
        CamFPS._Inst.SetMouseLock(enabled);
    }

    public void nextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
