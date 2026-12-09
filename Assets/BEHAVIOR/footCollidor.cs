using UnityEngine;

public class footCollidor : MonoBehaviour
{
    private Rigidbody2D knight;

    public float jumpforce= 10f;
    void Start()
    {
        knight = GetComponentInParent<Rigidbody2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("enemy") && knight.linearVelocity.y < 0 )
        {
            knight.linearVelocity = new Vector2(knight.linearVelocity.x, jumpforce);
            if(collision.GetComponent<slime>())
            {
                collision.GetComponent<slime>().GotHit();
            }
        }
    }
    
}