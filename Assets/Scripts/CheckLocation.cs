using UnityEngine;

public class CheckLocation : MonoBehaviour
{   
    public Rigidbody player;

    private void Start()
    {
        Vector3 localSpawnPosition;
        if (GameManager.SceneCounter % 4 == 2)
        {
            localSpawnPosition = new Vector3(-1f, 1f, -0.17f);
        }
        else if (GameManager.SceneCounter % 4 == 0)
        {
            localSpawnPosition = new Vector3(143f, 1f, -0.17f);
        }
        else
        {
            return;
        }

        Transform playerParent = player.transform.parent;
        Vector3 worldSpawnPosition;
        if (playerParent != null)
        {
            worldSpawnPosition = playerParent.TransformPoint(localSpawnPosition);
        }
        else
        {
            worldSpawnPosition = localSpawnPosition;
        }
        player.position = worldSpawnPosition;
    }
}
