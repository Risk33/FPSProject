using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{

    public float interactionRange = 3f;

    Camera cam;

    PickUp target;

    private void Awake()
    {
        cam = GetComponentInChildren<Camera>();
    }

    private void Update()
    {
        UpdateLookTarget();
    }

    void OnInteract()
    {
        if (target != null)
        {
            target.DoPickUp();
            FPSUIManager._Inst.GunUpdate(target.weaponPrefeb.name, target.weaponPrefeb.GetComponent<Gun>().magSize);
        }
        if (target == null)
            Debug.Log("target이 null 입니다.");
    }

    private void UpdateLookTarget()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        PickUp hitPickUp = null;

        if (Physics.Raycast(ray, out RaycastHit info, interactionRange))
            hitPickUp = info.collider.GetComponentInParent<PickUp>();

        if (hitPickUp != target) // 레이 충돌시 예외 처리 및 갱신
        {
            if (target != null)
                target.SetLookAt(false);

            if (hitPickUp != null)
                hitPickUp.SetLookAt(true);

            target = hitPickUp;
        }

    }
}
