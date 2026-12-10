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
        if (GameManager.SceneCounter == 20 && ConvoFinished == false && dialogueIndex != 12)
        {
            dialogueText.text = "Press E To Talk With Yourself";
        }
    }

    public void Interact()
    {
        if (GameManager.SceneCounter == 20 && !ConvoFinished)
        {
            dialogueIndex++;
            if (dialogueIndex == 1)
            {
                audio1.Play();
            }
            if (dialogueIndex == 2)
            {
                audio2.Play();
            }
            if (dialogueIndex == 3)
            {
                audio3.Play();
            }
            if (dialogueIndex == 4)
            {
                audio4.Play();
            }
            if (dialogueIndex == 5)
            {
                audio5.Play();
            }
            if (dialogueIndex == 6)
            {
                audio6.Play();
            }
            if (dialogueIndex == 7)
            {
                audio7.Play();
            }
            if (dialogueIndex == 8)
            {
                audio8.Play();
            }
            if (dialogueIndex == 9)
            {
                audio9.Play();
            }
            if (dialogueIndex == 10)
            {
                audio10.Play();
            }
            if (dialogueIndex == 11)
            {
                audio11.Play();
            }
            if (dialogueIndex == 12)
            {
                audio12.Play();
                dialogueText.text = "Press E To Return";
            } 
            if (dialogueIndex == 13)
            {
                ConvoFinished = true;
                rb.transform.localPosition = new Vector3(117.4915f, 0.9999999f, -0.7449713f);
                player.GetComponent<PlayerMovement>().enabled = true;
                return;
            }
        }
    }
}
