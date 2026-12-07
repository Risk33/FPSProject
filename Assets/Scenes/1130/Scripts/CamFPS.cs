using System.Collections;
using System.Threading;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CamFPS : MonoBehaviour
{

    public float mouseSensitivity = 200f;

    public float tempMouseSensitivity = 200f;

    public Transform cam;

    public RectTransform bulletSpread;

    public bool canMove;
    float xRotation = 0f;

    Vector2 lookInput;

    

    private void Awake()
    {
        _Inst = this;

        initCamPos = cam.localPosition;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private IEnumerator Start()
    {
        yield return null;
        yield return null;
        yield return null;
    }

    public void SetMouseLock(bool isLocked)
    {
        if (isLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;

            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;

            Cursor.visible = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!canMove) return;
        HandleMouseLook();

        if (FPSHP._Inst.IsDead) return;

        HandleShake();
    }

    private void HandleMouseLook()
    {
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -85f, 85f);

        cam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }

    public float shakeDuration = 0f;
    public float shakeMagnitude = 0.1f;
    public float shakeFadeSpeed = 1.5f;

    Vector3 initCamPos;

    public static CamFPS _Inst { get; private set; }


    /// <summary>
    /// 반동 조절, 5도 기준
    /// </summary>
    /// <param name="amount"> y축 증가량</param>
    /// <param name="xShakeAmount"> 좌우 흔들림</param>
    public void HandleRecoil(float amount = 5f, float xShakeAmount = 0f)
    {
        xRotation -= amount;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);
        cam.localRotation = Quaternion.Euler(xRotation,0,0);
        
        transform.Rotate(new Vector3(0, Random.Range(-xShakeAmount, xShakeAmount), 0));
    }

    void HandleShake()
    {
        if (shakeDuration > 0f)
        {
            cam.localPosition = initCamPos + Random.insideUnitSphere * shakeMagnitude;

            shakeDuration -= Time.deltaTime * shakeFadeSpeed;

        }
        else
        {
            cam.localPosition = initCamPos;
        }
    }

    public void AddShake(float dur, float mag)
    {
        shakeDuration = dur;
        shakeMagnitude = mag;
    }
}
