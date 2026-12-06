using UnityEngine;

public class WalkingNPC : MonoBehaviour
{
    public Rigidbody NPC;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        Vector3 position = NPC.position;
        position.x = Mathf.MoveTowards(position.x, 100f, 1f * Time.fixedDeltaTime);
        NPC.MovePosition(position);
    }
}
