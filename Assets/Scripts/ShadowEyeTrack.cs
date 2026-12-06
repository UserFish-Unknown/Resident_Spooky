using UnityEngine;

public class ShadowEyeTrack : MonoBehaviour
{
    public Transform player;

    void LateUpdate()
    {
        // Calculate the rotation that points the forward vector toward the player
        Quaternion targetRotation = Quaternion.LookRotation(player.position - transform.position);
        
        // Smoothly rotate toward the target rotation
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 200f * Time.deltaTime);
    }
}
