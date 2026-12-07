using UnityEngine;

public class FPSHP : MonoBehaviour
{
    public int health = 100;

    public bool IsDead => health <= 0;

    protected int maxHealth;

    public static FPSHP _Inst { get; private set; }

    private void Awake()
    {
        _Inst = this;

        maxHealth = health;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.gameObject.CompareTag("EnemyBullet"))
        { DecreaseHealth(10);}    
    }

    private void DecreaseHealth(int damage)
    {
        health -= damage;

        CamFPS._Inst.AddShake(0.2f, 0.2f);

        UIMGR._Inst.InstantiateHitUI();

        if (IsDead) Die();
    }

    private void Die()
    {
       GMFPS.instance.StartCoroutine(GMFPS.instance.SlowDown("»ç¸Á"));
    }
}
