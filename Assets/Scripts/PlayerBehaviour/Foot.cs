using UnityEngine;

public class Foot : MonoBehaviour
{
    private ParticleSystem kickVFX;
    [SerializeField] private ParticleSystem kickVFXPrefab;
    int strength;

    private void Start()
    {
        
    }
    private void Update()
    {
        

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball") && gameObject.CompareTag("Foot"))
        {
            PlayerBehaviour owner = GetComponentInParent<PlayerBehaviour>();

            kickVFX = Instantiate(kickVFXPrefab, transform.position, Quaternion.identity);
            int strength;

            if (BallSpawner.Ballinstance.index == 0) // Basketball
                strength = Random.Range(23, 25);
            else if (BallSpawner.Ballinstance.index == 1) // Football
                strength = Random.Range(25, 30);
            else if (BallSpawner.Ballinstance.index == 2) // Volleyball
                strength = 1;
            else
                strength = 0;

            if (owner != null && owner.CanSuperKick)
                strength = Random.Range(40, 60);

            Vector2 direction = (collision.transform.position - transform.root.position).normalized;
            direction = new Vector2(direction.x, 0.4f).normalized;

            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(direction * strength, ForceMode2D.Impulse);

            SoundManager.Instance?.Play(SoundId.FootKick);
            Destroy(kickVFX.gameObject, 1f);
        }
    }

}
