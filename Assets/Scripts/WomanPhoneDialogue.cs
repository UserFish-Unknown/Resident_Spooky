using UnityEngine;
using TMPro;

public class WomanPhoneDialogue : MonoBehaviour, IInteractable
{
    private int dialogueIndex = 0;
    public TextMeshProUGUI dialogueText;
    private string[] dialogueLines = new string[]
    {
        "-been on about this. I already told you I'll come over later.",
        "...",
        "Look, I have to watch Timmy right now, so just wait for me.",
        "...",
        "Yeah, yeah, I know. I won't ditch this time.",
        "...",
        "Are you trying to make me forget about my cousin?",
        "...",
        "WOW!",
        "...",
        "Yeah, I know the address. I'll see you guys at the bar."
    };

    public void Interact()
    {
        int firstLine;
        int endLine;

        if (GameManager.SceneCounter == 2)
        {
            firstLine = 0;
            endLine = dialogueLines.Length;
        }
        else
        {
            return;
        }

        if (dialogueIndex == endLine)
        {
            dialogueText.text = "Press E To Interact";
            dialogueIndex = firstLine;
            return;
        }

        dialogueText.text = dialogueLines[dialogueIndex++];
    }
}
