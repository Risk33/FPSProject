using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public bool canMove;
    [Header("Weapon Setting")]
    public Gun gun;
    public Transform gunHolder;

    bool isShootingGun = false;

    void OnShoot() {  isShootingGun=true; 
        if(gun != null && !gun.isAutomatic)
        {
            gun.TryShoot();
        }
    }

    void OnShootRelease() { isShootingGun = false; }

    void OnReload() { isShootingGun = false;}

    public void OnDrop()
    {
        Gun gun = this.gun as Gun;

        if (gun != null)
        {
            gun.Drop();
            this.gun = null;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!canMove) return;
        if (isShootingGun && gun != null && gun.isAutomatic)
            gun.TryShoot();
    }
}
