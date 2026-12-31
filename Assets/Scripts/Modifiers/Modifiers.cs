using System.Collections;
using UnityEngine;

public class Modifiers : MonoBehaviour
{
    [SerializeField] float modifierDuration = 10f;
    [SerializeField] string modifierType;
    [SerializeField] Transform point1;
    [SerializeField] Transform point2;
 
    [SerializeField] private float moveAmount = 0.3f;
    [SerializeField] private float moveSpeed = 2f;

    private Vector2 direction;
    private float startY;
    public static Modifiers instance;
    public bool canStrike2Goals = false;
    public bool canSuperKick = false;

    private void OnEnable()
    {   
        instance = this;
        direction = Random.insideUnitCircle.normalized;
        startY = transform.position.y;
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Collider2D>().enabled = true;
    }

    void Update()
    {
        
        float newY = startY + Mathf.Sin(Time.time * moveSpeed) * moveAmount;

        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, newY, 0);

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player1") || collision.gameObject.CompareTag("Player2") || collision.gameObject.CompareTag("Ball"))
        {
            SoundManager.Instance?.Play(SoundId.ModifierActivate);
            string p1Modifier = ApplyRandomModifier(PlayerBehaviour.P1instance);
            string p2Modifier = ApplyRandomModifier(PlayerBehaviour.P2instance);

            modifierType = $"P1: {p1Modifier} | P2: {p2Modifier}";
            UImanager.instance.CallModifierTxt(modifierType, modifierDuration);

            OBJpooler.Instance.ReturnObject(gameObject);
        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            direction = Vector2.Reflect(direction, -direction).normalized;
            startY = transform.position.y;
        }
    }

    string ApplyRandomModifier(PlayerBehaviour player)
    {
        string[] modifiers =
        {
            "2XSPEED",
            "FLY",
            "SMALL",
            "BIGPLAYER",
            "INVISIBLE",
            "STRIKE2GOALS",
            "SUPERKICK"
        };

        string selectedModifier = modifiers[Random.Range(0, modifiers.Length)];

        switch (selectedModifier)
        {
            case "2XSPEED":
                player.StartCoroutine(SpeedRoutine(player, modifierDuration * 1.5f));
                break;

            case "FLY":
                player.StartCoroutine(Fly(player));
                break;

            case "SMALL":
                player.StartCoroutine(Small(player));
                break;

            case "BIGPLAYER":
                player.StartCoroutine(Big(player));
                break;

            case "INVISIBLE":
                player.StartCoroutine(Invisible(player));
                break;
            case "STRIKE2GOALS":
                player.StartCoroutine(Strike2Goals(player, modifierDuration));
                break;

            case "SUPERKICK":
                player.StartCoroutine(SuperKick(player, modifierDuration));
                break;
        }

        return selectedModifier;
    }

    IEnumerator SpeedRoutine(PlayerBehaviour player, float duration)
    {
        float originalSpeed = player.Speed;
        player.Speed = originalSpeed * 2f;

        yield return new WaitForSeconds(duration);

        player.Speed = originalSpeed;
    }

    IEnumerator Fly(PlayerBehaviour player)
    {
        float originalMaxJumpForce = player.MaxJumpForce;

        player.CanFly = true;
        player.MaxJumpForce = modifierDuration;

        yield return new WaitForSeconds(modifierDuration);

        player.CanFly = false;
        player.MaxJumpForce = originalMaxJumpForce;
    }

    IEnumerator Small(PlayerBehaviour player)
    {
        Vector3 originalScale = player.transform.localScale;
        player.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        yield return new WaitForSeconds(modifierDuration);

        player.transform.localScale = originalScale;
    }

    IEnumerator Big(PlayerBehaviour player)
    {
        Vector3 originalScale = player.transform.localScale;
        player.transform.localScale = new Vector3(2.5f, 2.5f, 1f);

        yield return new WaitForSeconds(modifierDuration);

        player.transform.localScale = originalScale;
    }

    IEnumerator Invisible(PlayerBehaviour player)
    {
        SpriteRenderer spriteRenderer = player.GetComponent<SpriteRenderer>();

        spriteRenderer.enabled = false;
        player.leg.enabled = false;

        yield return new WaitForSeconds(modifierDuration);

        spriteRenderer.enabled = true;
        player.leg.enabled = true;
    }
    
    IEnumerator Strike2Goals(PlayerBehaviour player, float duration)
    {
        canStrike2Goals = true;
        yield return new WaitForSeconds(duration);
        canStrike2Goals = false;
    }

    IEnumerator SuperKick(PlayerBehaviour player, float duration)
    {
        player.CanSuperKick = true;
        yield return new WaitForSeconds(duration);
        player.CanSuperKick = false;
    }
}
