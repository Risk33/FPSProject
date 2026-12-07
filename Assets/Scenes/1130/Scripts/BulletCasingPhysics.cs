using UnityEngine;

public class BulletCasingPhysics : MonoBehaviour
{
    public float amount;

    public enum Dir
    {
        right, left, up, down
    }

    public Dir dir;

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();


        switch (dir)
        {
            case Dir.right:
                rb.AddForce(Vector3.right * amount, ForceMode.Impulse);
                break;
            case Dir.left:
                rb.AddForce(Vector3.left * amount, ForceMode.Impulse);
                break;
            case Dir.down:
                rb.AddForce(Vector3.down * amount, ForceMode.Impulse);
                break;
            case Dir.up:
                rb.AddForce(Vector3.up * amount, ForceMode.Impulse);
                break;
        }
    }
}
