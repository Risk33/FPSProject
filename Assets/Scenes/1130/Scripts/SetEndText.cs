using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class SetEndText : MonoBehaviour
{
    [SerializeField] PlayableDirector endDr;
    [SerializeField] AudioClip boom;

    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI timeTaken;
    [SerializeField] TextMeshProUGUI totalTimeTaken;
    [SerializeField] Button btn;
    [SerializeField] TextMeshProUGUI btnText;

   public void SetText(string text = "ป๙วร")
    {
        if (text == "ป๙วร") {
            titleText.text = text;
            timeTaken.text = IntToMin.FloatToMinSec(SingleTonTimer._inst.CurTime);
            totalTimeTaken.text = IntToMin.FloatToMinSec(SingleTonTimer._inst.TotalTime);
        }
        else
        {

        } 
    }

    public void SoundPlay()
    {
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.clip = boom;
        src.Play();
    }

    public void 
}
