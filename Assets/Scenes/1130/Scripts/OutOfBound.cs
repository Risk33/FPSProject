using UnityEngine;

public class OutOfBound : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GMFPS.instance.StartCoroutine(GMFPS.instance.SlowDown("Ãß¶ô»ç"));
        }
    }
}
