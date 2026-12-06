using UnityEngine;
using TMPro;

public class WomanTalkingDialogue : MonoBehaviour, IInteractable
{
    private int dialogueIndex = 0;
    public TextMeshProUGUI dialogueText;
    private string[] dialogueLines = new string[]
    {
        "Woman 1: My kid keeps throwing tantrums.",
        "Woman 2: Been there. When Theo was younger, he would keep whining about not wanting to go to school.",
        "Woman 1: I keep telling him he can't breakdance or else he'll hurt himself, but he does it anyway.",
        "Woman 2: That sounds AWFUL.",
        "Woman 1: Did you hear?",
        "Woman 2: Hear what?",
        "Woman 1: About Charlie.",
        "Woman 2: No, what happened?",
        "Woman 1: For the past few days, I've been trying to reach her.",
        "Woman 1: I called her, texted her, and even knocked on her door. She never answered.",
        "Woman 2: That's strange. But she could've been busy.",
        "Woman 1: No, but you know what happens next?",
        "Woman 1: I get a call from the police last night saying that they searched her house.",
        "Woman 1: There was no sign of a struggle, so they think she...",
        "Woman 1: You know...",
        "Woman 2: ...",
        "Woman 2: Oh god..."
    };

    public void Interact()
    {
        int firstLine;
        int endLine;

        if (GameManager.SceneCounter == 6)
        {
            firstLine = 0;
            endLine = 4;
        }
        else if (GameManager.SceneCounter == 10)
        {
            firstLine = 4;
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
