using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RollingBall : MonoBehaviour
{
    [SerializeField] private float hitForce = 10f;
    private Rigidbody ball;

    private void Awake()
    {
        ball = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        PlayerMovement player = collision.collider.GetComponentInParent<PlayerMovement>();
        if (player == null)
            return;

        Vector3 direction = ball.worldCenterOfMass - player.transform.position;
        direction = Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
        if (direction.sqrMagnitude == 0f)
            return;

        ContactPoint contact = collision.GetContact(0);
        ball.AddForceAtPosition(direction * hitForce, contact.point, ForceMode.Impulse);
    }
}
