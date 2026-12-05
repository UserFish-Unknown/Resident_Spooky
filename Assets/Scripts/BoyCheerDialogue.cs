using UnityEngine;
using TMPro;

public class BoyCheerDialogue : MonoBehaviour, IInteractable
{
    private int dialogueIndex = 0;
    public TextMeshProUGUI dialogueText;
    private string[] dialogueLines = new string[]
    {
        "Do you see this?",
        "He's been at it for 10 minutes now.",
        "I don't know how he does it.",
        "I wanna try, but mom won't let me.",
        "Said 'pick better friends. Those two you hang out with are bad influences.'",
        "I don't get it.",
        "Mom said we're moving towns in a few days.",
        "She said there's scary stuff happening.",
        "People are not having as much fun anymore.",
        "So I'm playing with my friends while I still can."
    };

    public void Interact()
    {
        int firstLine;
        int endLine;

        if (GameManager.SceneCounter == 6)
        {
            firstLine = 0;
            endLine = 6;
        }
        else if (GameManager.SceneCounter == 10)
        {
            firstLine = 6;
            endLine = dialogueLines.Length;
        }
        else
        {
            return;
        }

        if (dialogueIndex < firstLine || dialogueIndex > endLine)
            dialogueIndex = firstLine;

        if (dialogueIndex == endLine)
        {
            dialogueText.text = "Press E To Interact";
            dialogueIndex = firstLine;
            return;
        }

        dialogueText.text = dialogueLines[dialogueIndex++];
    }
}
