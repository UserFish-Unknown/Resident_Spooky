using UnityEngine;
using TMPro;

public class ShadowTeleport : MonoBehaviour
{

    public TextMeshProUGUI dialogueText;
    public Rigidbody player;
    public GameObject playerManage;

    void Start()
    {
        if (GameManager.SceneCounter == 20)
        {
            dialogueText.gameObject.SetActive(true);
            dialogueText.text = "I should just get this over with already.";
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.attachedRigidbody == player)
        {
            playerManage.GetComponent<PlayerMovement>().enabled = false;
            playerManage.GetComponent<PlayerMovement>().footsteps.Stop();
            player.transform.localPosition = new Vector3(60.1f, 1.127943f, -92.32431f);
            dialogueText.gameObject.SetActive(false);
        }
    }
}
