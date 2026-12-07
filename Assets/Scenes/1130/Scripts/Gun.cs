using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem.Android;

public class Gun : MonoBehaviour
{
    /// <summary>
    /// 총기 관련 스크립트 조준은 weaponsway와 pickup에서 설정됩니다.
    /// </summary>
    [Header("Gun Setting")]
    public bool isAutomatic = true;
    public float reloadTime = 1.0f;
    public float fireRate = 0.15f;
    public int magSize = 25;
    public float maxRange = 100f;
    public float bulletSpreadAmount = 1.0f;
    public float bulletSpreadMult = 1.0f;
    public float bulletSpreadRecoverRate = 100f;
    public float maxBulletSpread = 300f;
    public AudioClip _shootSfx;
    public Animator _animator;
    public AnimationClip reloadClip;
    float tempBulletSpreadMult = 1f;
    WeaponSway _weaponSway;

    [Header("Zoom Setting")]
    public float targetFOV = 40;
    private float curFOV;

    [Header("Bullet Setting")]
    public GameObject bulletPrefeb;
    public Transform bulletSpawnPoint;
    public GameObject bulletCasingPrefeb;
    public Transform bulletCasingSpawnPoint;

    [Header("Shotgun Setting")]
    public int pelletCount = 1;           // 1 = normal gun, 8 = shotgun
    public float pelletSpreadAngle = 0f;  // cone size in degrees

    [Header("Recoil Setting")]
    public float recoilDist = 0.1f;
    public float recoilSpeed = 50f;
    public float recoilY = 1f;
    public float recoilX = 1f;
    CamFPS fpscam;

    [Header("Drop Setting")]
    public GameObject droppedWeaponPrefeb;

    [Header("Effects")]
    public GameObject weaponFlashPrefeb;

    [Header("SoundEffects")]
    public AudioClip[] clips;

    int curAmmo = 25;
    bool isZoomed = false;
    bool isReloading = false;
    float nextTimeToFire = 0f;

    Quaternion initRotation;
    Vector3 initPosition;

    Vector3 reloadRotationOffset = new Vector3(66, 50, 50);

    RectTransform bulletSpread;
    Coroutine crtRecoil = null;
    Camera cam;

    private void Awake()
    {
        cam = Camera.main;
    }
    void Start()
    {
        _weaponSway = GetComponentInParent<WeaponSway>();
        fpscam = GetComponentInParent<CamFPS>();
        curFOV = cam.fieldOfView;
        bulletSpread = CamFPS._Inst.bulletSpread;
        curAmmo = magSize;
        initRotation = transform.localRotation;
        initPosition = transform.localPosition;
    }

    void Zoom()
    {
        bool wantZoom = Input.GetMouseButton(1) &&
        !isReloading;

        if (!wantZoom)
        {
            FPSUIManager._Inst.ShowCrossHair();
            cam.fieldOfView =
            Mathf.MoveTowards(cam.fieldOfView, curFOV, 100 * Time.deltaTime);
            _weaponSway.UnZoom(100);
            if (curFOV - cam.fieldOfView < 0.1f)
                isZoomed = false;
            _weaponSway.isZoomed = isZoomed;
        }
        else
        {
            FPSUIManager._Inst.HideCrossHair();
            cam.fieldOfView =
        Mathf.MoveTowards(cam.fieldOfView, targetFOV, 100 * Time.deltaTime);
            _weaponSway.Zoom(100);
            if (curFOV - cam.fieldOfView > 0.1f)
                isZoomed = true;
            _weaponSway.isZoomed = isZoomed;
        }
    }

    public void PlayCertainAudioClip(int num)
    {
        AudioManager._Inst.PlaySfx(clips[num], 0.3f);
    }
    public void Drop()
    {
        Instantiate(droppedWeaponPrefeb, transform.position, transform.rotation);

        Destroy(gameObject);
    }
    public void TryShoot()
    {
        if (isReloading) return;

        if (Time.time < nextTimeToFire) return;

        if (curAmmo <= 0) return;


        Vector3 targetPt = GetTargetPoint();

        float targetXSpread, targetYSpread;

        if (Time.time - nextTimeToFire < 0.1f)
        {
            //temp bulletmult 넣어서 회복 타이머 따로 구현
            tempBulletSpreadMult *= bulletSpreadMult;
        }

        Vector3 shootDir;

        if (isZoomed)
        {
            fpscam.HandleRecoil(recoilY, recoilX);
            shootDir = (targetPt - bulletSpawnPoint.position).normalized;
        }
        else {
            targetXSpread = bulletSpread.rect.width + bulletSpreadAmount * tempBulletSpreadMult;
            targetYSpread = bulletSpread.rect.height + bulletSpreadAmount * tempBulletSpreadMult;

        float maxXAmount = Mathf.Min(targetXSpread, maxBulletSpread);
        float maxYAmount = Mathf.Min(targetYSpread, maxBulletSpread);
        
        bulletSpread.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxXAmount);
        bulletSpread.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, maxYAmount);

        shootDir = (targetPt - bulletSpawnPoint.position).normalized;
        }
        
        CamFPS._Inst.AddShake(0.1f, 0.1f);

        AudioManager._Inst.PlaySfx(_shootSfx, 0.3f);

        //히트 스캔으로 변경
        Quaternion aim = Quaternion.LookRotation(shootDir);
        for (int i = 0; i < pelletCount; i++)
        {
            Vector2 r = UnityEngine.Random.insideUnitCircle * pelletSpreadAngle;   // random point in a circle
            Quaternion pelletRot = aim * Quaternion.Euler(r.y, r.x, 0f);
            Instantiate(bulletPrefeb, bulletSpawnPoint.position, pelletRot);
        }
        Instantiate(weaponFlashPrefeb, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        Instantiate(bulletCasingPrefeb, bulletCasingSpawnPoint.position, Quaternion.LookRotation(shootDir));


        if (crtRecoil != null ) StopCoroutine(crtRecoil);

        _animator.SetTrigger("Shoot");
        //crtRecoil = StartCoroutine(CRTRecoil());
        
        nextTimeToFire = Time.time + fireRate;

        --curAmmo;
        FPSUIManager._Inst.AmmoUpdate(curAmmo);
    }
    
    protected Vector3 GetTargetPoint()
    {
        // ray, bulletSpread 내부 영역에서 무작위 좌표 선택
        float curXSpread = bulletSpread.rect.width;
        float curYSpread = bulletSpread.rect.height;

        Vector3 rayTargetPoint = new Vector3(0.5f + (UnityEngine.Random.value - 0.5f) * curXSpread / Screen.width, 0.5f + (UnityEngine.Random.value - 0.5f) * curYSpread / Screen.height);
        
        if (isZoomed) rayTargetPoint = new Vector3(0.5f, 0.5f);
        
        Ray ray = cam.ViewportPointToRay(rayTargetPoint);

        if (Physics.Raycast(ray, out RaycastHit hit, maxRange))
        {
            return hit.point;
        }
        else
        {
            return ray.GetPoint(maxRange);
        }
    }

    protected IEnumerator CRTReload()
    {
        isReloading = true;

        Quaternion targetRot = Quaternion.Euler(initRotation.eulerAngles + reloadRotationOffset);


        float halfReload = reloadTime * 0.5f;

        float t = 0;
        _animator.speed = reloadClip.length / reloadTime;

        _animator.SetTrigger("Reload");
        
        yield return new WaitForSeconds(reloadTime + 0.1f);

        /*
        while (t < halfReload) {
            t += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(initRotation, targetRot, t / halfReload);
            yield return null;
        }

        t = 0f;
        while (t < halfReload) { 
            t += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(targetRot, initRotation, t / halfReload);
            yield return null;
        }
        */
        _animator.speed = 1f;

        curAmmo = magSize;

        isReloading = false;
    }

    protected IEnumerator CRTRecoil()
    {
        if (isZoomed) yield return null;
        Vector3 recoilTarget = initPosition + new Vector3(recoilDist / 2, 0, recoilDist);

        float t = 0;

        while (t < 0.3f)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(initPosition, recoilTarget, t);
            yield return null;
        }

        t = 0f;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(recoilTarget, initPosition, t);
            yield return null;
        }

        transform.localPosition = initPosition;
    }

    float t;
    float direction = 1;

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.R) && (curAmmo < magSize) && !isReloading)
        //{
        //    //StartCoroutine(CRTReload()); //애니메이션 트리거로 바꾸기
        //    _animator.speed = reloadClip.length / reloadTime;
        //    isReloading = true; _animator.SetTrigger("Reload");
        //    float timer = reloadTime;
        //    while(timer > 0f)
        //    {
        //        timer -= Time.deltaTime;
        //    }
        //    curAmmo = magSize;
        //    _animator.speed = 1;
        //   isReloading = false;
        //}

        if (Input.GetKeyDown(KeyCode.R) && curAmmo < magSize && !isReloading)
            StartCoroutine(CRTReload());

        if (tempBulletSpreadMult > 1f)
            tempBulletSpreadMult -= Time.deltaTime;
        else tempBulletSpreadMult = 1f;

        Vector2 size =
        Vector2.MoveTowards(bulletSpread.rect.size, Vector2.zero, bulletSpreadRecoverRate * Time.deltaTime);

        bulletSpread.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
        bulletSpread.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
        // spread, 0에 가까울 수록 느리게 회복
        Zoom();
    }

    //private IEnumerator HandleSpreadRecover() 
}
