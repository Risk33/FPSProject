using TMPro;
using UnityEngine;

public class IntToMin : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;

    public static string FloatToMinSec(float time)
    {
        int s, m;

        s = (int)(time % 60);
        m = (int)(time / 60);

        string sec, min;

        sec = s >= 10 ? s.ToString() : "0"+ s;
        min = m >= 10 ? m.ToString() : "0" + m;

        return min + ":" + sec;
    }
    // Update is called once per frame
    void Update()
    {
        timeText.text = FloatToMinSec(SingleTonTimer._inst.CurTime);
    }
}
