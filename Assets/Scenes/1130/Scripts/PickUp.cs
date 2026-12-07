using UnityEngine;

public class PickUp : MonoBehaviour
{
    // 무기에 부착될 집을때 필요한 정보들
    [Header("highlight Setting")]
    public Material highLightMaterial;
    Material[] originalMaterials;
    MeshRenderer[] meshRenderers;

    [Header("weapon Setting")]
    public GameObject weaponPrefeb;
    public Vector3 zoomedPosition; //줌할때 이동될 좌표
    bool isLookedAt = false;
    PlayerShoot ps;

    private void Awake()
    {
        meshRenderers = GetComponentsInChildren<MeshRenderer>();

        originalMaterials = new Material[meshRenderers.Length];
        for (int i = 0; i < meshRenderers.Length; ++i)
            originalMaterials[i] = meshRenderers[i].material;

        ps = FindFirstObjectByType<PlayerShoot>();

    }

    public void SetLookAt(bool isLookedAt)
    {
        if (isLookedAt == this.isLookedAt) return;

        this.isLookedAt = isLookedAt; 

        if (this.isLookedAt)
        {
            foreach (MeshRenderer mr in meshRenderers)
                mr.material = highLightMaterial;
        }   
        else
        {
            for (int i = 0; i< meshRenderers.Length; ++i)
            {
                meshRenderers[i].material = originalMaterials[i];
            }
        }

        Debug.Log(name + "에서 SetLookAt 호출됨");
    }

    public void DoPickUp()
    {
        if (!isLookedAt) return;

        
        if (ps != null)
        {
            ps.OnDrop();

            GameObject newWeapon = Instantiate(weaponPrefeb, ps.gunHolder);
            WeaponSway targetZoom = ps.GetComponentInChildren<WeaponSway>();
            targetZoom.targetLoc = zoomedPosition;
            newWeapon.transform.localPosition = Vector3.zero;
            //newWeapon.transform.localRotation = Quaternion.identity;

            ps.gun = newWeapon.GetComponent<Gun>();

            Destroy(gameObject);
        }
    }
}
