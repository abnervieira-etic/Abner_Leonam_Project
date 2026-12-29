using UnityEngine;

public class Foot : MonoBehaviour
{
    [SerializeField] private ParticleSystem kickVFX;
    int strength;

    private void Update()
    {
        if (kickVFX.isPlaying)
        {
            kickVFX.transform.position = transform.position;
        }

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball") && gameObject.CompareTag("Foot"))
        {
            kickVFX.Play();

            int strength;

            if (BallSpawner.Ballinstance.index == 0) // Basketball
                strength = Random.Range(23, 25);
            else if (BallSpawner.Ballinstance.index == 1) // Football
                strength = Random.Range(25, 30);
            else if (BallSpawner.Ballinstance.index == 2) // Volleyball
                strength = 1;
            else
                strength = 0;

            if (Modifiers.instance.canSuperKick)
                strength = Random.Range(40, 60);

            Vector2 direction = (collision.transform.position - transform.root.position).normalized;
            direction = new Vector2(direction.x, 0.4f).normalized;

            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(direction * strength, ForceMode2D.Impulse);
        }
    }

}
