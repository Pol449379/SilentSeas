using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileVelocity;
    [SerializeField] private float turnSpeed;
    [SerializeField] private InputActionReference fireRight;
    [SerializeField] private InputActionReference fireLeft;
    [SerializeField] private InputActionReference sail;
    [SerializeField] private InputActionReference turn;
    
    private bool isSailing = false;

    void Update()
    {
        if (sail.action.WasPressedThisFrame())
        {
            float value = sail.action.ReadValue<float>();
            isSailing = value > 0f;
        }

        {
            float value = turn.action.ReadValue<float>();
            GetComponent<Rigidbody2D>().linearVelocity = isSailing ? transform.up : Vector2.zero;
            GetComponent<Rigidbody2D>().angularVelocity = isSailing ? value * turnSpeed : 0f;
        }

        if (fireRight.action.WasPressedThisFrame())
        {
            Fire(-90);
        }

        if (fireLeft.action.WasPressedThisFrame())
        {
            Fire(90);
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
