using UnityEngine;
using TMPro;

public class BossPhoneDialogue : MonoBehaviour, IInteractable
{

    public TextMeshProUGUI dialogueText;
    public bool ConvoFinished = false;
    bool ConvoStarted = false;
    private int dialogueIndex = 0;
    private string[] phoneCallDialogue = new string[]
    {
        "Hey, why are you late?",
        "I'm really sorry. I had to clean up a glass that shattered overnight.",
        "*sigh* Fine. Just hurry up and clock in.",
        "Yes sir, I'll be there soon."
    };
    

    void Update()
    {
        if (GameManager.SceneCounter == 6 && ConvoFinished == false && ConvoStarted == false)
        {
            dialogueText.text = "Press E To Pick Up Phone";
        }
    }

    public void Interact()
    {
        if (GameManager.SceneCounter == 6 && !ConvoFinished)
        {
            ConvoStarted = true;
            if (dialogueIndex == phoneCallDialogue.Length)
            {
                dialogueText.text = "Press E To Interact";
                dialogueText.fontStyle = FontStyles.Normal;
                ConvoFinished = true;
                return;
            }

            if (dialogueIndex % 2 == 0)
            {
                dialogueText.fontStyle = FontStyles.Italic;
            }
            else
            {
                dialogueText.fontStyle = FontStyles.Normal;
            }
            dialogueText.text = phoneCallDialogue[dialogueIndex++];
        }
    }
}
