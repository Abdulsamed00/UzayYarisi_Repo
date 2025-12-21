using UnityEngine;

public class PlanetGravityManager : MonoBehaviour
{
    [Header("Bu gezegenin yer çekimi (pozitif gir, kod negatif yapacak)")]
    public float gravityValue = 10f; // 10 → Dünya, 2 → Ay, 20 → Jupiter

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Player2"))
        {
            // Gravity'yi aşağı yöne uygula
            Physics2D.gravity = new Vector2(0, -gravityValue);
        }
    }
}