using UnityEngine;

public class AcidDrop : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag != "LemmmingPart")
        {
            Destroy(gameObject);
        }
    }
}
