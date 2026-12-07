using TMPro;
using UnityEngine;

public class FPSUIManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI gunName;
    [SerializeField] TextMeshProUGUI curAmmo;
    [SerializeField] CanvasGroup crossHair;

    public static FPSUIManager _Inst { get; private set; }
    private void Awake()
    {
        _Inst = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Init();
    }
    int maxAmmo;

    private void Init()
    {
        GunUpdate("Rifle", 25);
    }

    public void GunUpdate(string gunName, int maxAmmo)
    {
        this.gunName.text = gunName;
        curAmmo.text = maxAmmo + "/" + maxAmmo;
        this.maxAmmo = maxAmmo;
    }

    public void HideCrossHair()
    {
        crossHair.alpha = 0;
    }
    public void ShowCrossHair()
    {
        crossHair.alpha = 1;
    }

    public void AmmoUpdate(int curAmmo)
    {
        this.curAmmo.text = curAmmo + "/" + maxAmmo;
    }
}
