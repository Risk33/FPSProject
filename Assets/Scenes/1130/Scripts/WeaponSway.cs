using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    public bool isZoomed = false;

    [Header("회전 Sway 설정")]
    [SerializeField] private float smooth = 8f;
    [SerializeField] private float swayMultiplier = 2f;
    [SerializeField] private float maxAngle = 10f;

    [Header("Zoom transform 위치")]
    [SerializeField] public Vector3 targetLoc;
    Vector3 curPos;

    private Quaternion initialRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialRotation = transform.localRotation;
        curPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (isZoomed) return;

        float mouseX = Input.GetAxisRaw("Mouse X") * swayMultiplier;
        float mouseY = Input.GetAxisRaw("Mouse Y") * swayMultiplier;

        float yaw = Mathf.Clamp(mouseX, -maxAngle, maxAngle);
        float pitch = Mathf.Clamp(-mouseY, -maxAngle, maxAngle);

        Quaternion rotX = Quaternion.AngleAxis(pitch, Vector3.right);
        Quaternion rotY = Quaternion.AngleAxis(yaw, Vector3.up);

        Quaternion targetRotation = initialRotation * rotX * rotY;

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            smooth * Time.deltaTime
        );
    }

    public void Zoom(float time)
    {
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetLoc, time/100 * Time.deltaTime);
    }

    public void UnZoom(float time)
    {
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, curPos, time/100 * Time.deltaTime);
    }
}
