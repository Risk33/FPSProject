using UnityEngine;

public class UIMGR : MonoBehaviour
{
    public GameObject hitUIPrefab;
    public static UIMGR _Inst { get; private set; }

    private void Awake()
    {
        _Inst = this;
    }
    // Update is called once per frame
    public void InstantiateHitUI()
    {
        Instantiate(hitUIPrefab, transform);
    }
}
