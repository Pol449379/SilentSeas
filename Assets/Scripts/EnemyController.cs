using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileVelocity;
    [SerializeField] private float turnSpeed;


    private PlayerController player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        StartCoroutine(FireLoop(3f));
    }

    void Update()
    {
        Vector2 toPlayer = player.transform.position - transform.position;
        Vector2 target = toPlayer.magnitude >= 6f ? toPlayer : Vector2.Perpendicular(toPlayer);
        float side = Mathf.Sign(Vector2.SignedAngle(transform.up, target));

        Rigidbody2D rigidbody = GetComponent<Rigidbody2D>();
        rigidbody.linearVelocity = transform.up;
        rigidbody.angularVelocity = side * turnSpeed;

    }

    IEnumerator FireLoop(float seconds)
    {
        while (true)
        {
            yield return new WaitForSeconds(seconds);
            Vector2 toPlayer = player.transform.position - transform.position;
            float side = Mathf.Sign(Vector2.SignedAngle(transform.up, toPlayer));
            Fire(side * 90f);
        }
    }

    void Fire(float angle)
    {
        Quaternion rotation = transform.rotation * Quaternion.Euler(0, 0, angle);
        Vector3 position = transform.position + rotation * Vector2.up * 0.5f;

        GameObject projectile = Instantiate(projectilePrefab, position, rotation);
        projectile.GetComponent<Rigidbody2D>().linearVelocity = projectile.transform.up * projectileVelocity;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
        FindAnyObjectByType<GameState>().OnShipDestroyed(this.gameObject);
    }
}
