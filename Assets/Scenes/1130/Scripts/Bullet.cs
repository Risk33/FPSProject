using UnityEngine;

public class BulletFPS : MonoBehaviour
{
    [Header("Bullet Settings")]

    public float speed = 15f;

    public float lifeTime = 3f;

    public int damage = 10;

    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, lifeTime);
    }


    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"{name} hit {collision.gameObject.name} (layer {LayerMask.LayerToName(collision.gameObject.layer)})",collision.gameObject);
        Destroy(gameObject);
    }
}
