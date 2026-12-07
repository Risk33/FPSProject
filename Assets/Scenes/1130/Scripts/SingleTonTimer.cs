using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SingleTonTimer : MonoBehaviour
{
    private bool m_Running = false;
    float totalTime = 0;
    public float TotalTime { get { return totalTime; } }

    float curTimer = 0;
    public float CurTime { get { return curTimer; } }

    public static SingleTonTimer _inst { get; private set; }

    private void Awake()
    {
        if (_inst != null && _inst != this)
        {
            Destroy(gameObject);
            return;
        }

        _inst = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (_inst == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _inst = null;
        }
    }

    public void PauseTimer()
    {
        m_Running = false;
    }

    public void ResumeTimer()
    {
        m_Running = true;
    }

    public void AddTotalTime()
    {
        totalTime += curTimer;
    }

    public void ResetTotalTimer()
    {
        totalTime = 0;
    }

    public void ResetTimer()
    {
        curTimer = 0;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetTimer();
        PauseTimer();
    }

    // Update is called once per frame
    void Update()
    {
        if (m_Running) { 
            curTimer += Time.deltaTime;
        }
    }
}
