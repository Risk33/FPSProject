using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class StartSequence : MonoBehaviour
{
    // 스타트 버튼 - 레벨명 - 적 수 - 타이머 - 인게임 UI
    [SerializeField] CanvasGroup LevelIntroUI;
    [SerializeField] CanvasGroup EnemyIntro;
    [SerializeField] CanvasGroup EnemyText;
    [SerializeField] Transform enemyText;
    [SerializeField] CanvasGroup InGameUI;
    [SerializeField] GameObject timer;


    PlayableDirector pd;
    Vector3 enemyTexttrPos;



    private void Start()
    {
        enemyTexttrPos = enemyText.transform.position;
        LevelIntroUI.alpha = 0f;
        EnemyIntro.alpha = 0f;
        EnemyText.alpha = 0f;
        pd = GetComponent<PlayableDirector>();
    }

    public void SequenceStart()
    {
        pd.Play();
    }

    public void SetTimeScale(float timeScale)
    {
        Time.timeScale = timeScale;
    }

    public void SetInGameUIAlpha(float alpha)
    {
        InGameUI.alpha = alpha;
    }

    private IEnumerator LevelIntro()
    {
        if (LevelIntroUI.alpha < 1f)
        {
            LevelIntroUI.alpha = Mathf.MoveTowards(0, 1, 0.1f * Time.unscaledDeltaTime);
        }

        if (EnemyIntro.alpha < 1f)
        {
            EnemyIntro.alpha = Mathf.MoveTowards(0, 1, 0.1f * Time.unscaledDeltaTime);
        }

        EnemyText.alpha = 1f;

        enemyText.position = new Vector3(- Screen.width * 1.1f , enemyText.position.y);

        enemyText.position = Vector3.Lerp(enemyText.position, enemyTexttrPos, 0.5f * Time.unscaledDeltaTime);
        yield return null;
    }

}
