using UnityEngine;
using TMPro;

public class ChildDialogue : MonoBehaviour, IInteractable
{
    public GameObject player;
    public Rigidbody rb;
    public TextMeshProUGUI dialogueText;
    public bool ConvoFinished = false;
    private int dialogueIndex = 0;
    public AudioSource audio1;
    public AudioSource audio2;
    public AudioSource audio3;
    public AudioSource audio4;
    public AudioSource audio5;
    public AudioSource audio6;
    public AudioSource audio7;
    public AudioSource audio8;
    public AudioSource audio9;
    public AudioSource audio10;
    public AudioSource audio11;
    public AudioSource audio12;
    

    void Update()
    {
        if (GameManager.SceneCounter == 20 && ConvoFinished == false)
        {
            dialogueText.text = "Press E To Talk With Yourself";
        }
    }

    public void Interact()
    {
        if (GameManager.SceneCounter == 20 && !ConvoFinished)
        {
            if (dialogueIndex == 11)
            {
                dialogueText.text = "Press E To Return";
            } else if (dialogueIndex == 12)
            {
                ConvoFinished = true;
                rb.transform.localPosition = new Vector3(117.4915f, 0.9999999f, -0.7449713f);
                player.GetComponent<PlayerMovement>().enabled = true;
                return;
            }
           dialogueIndex++;
        }
    }
}
