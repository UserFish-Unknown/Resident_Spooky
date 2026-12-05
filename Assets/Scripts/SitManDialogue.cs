using UnityEngine;
using TMPro;

public class SitManDialogue : MonoBehaviour, IInteractable
{

    private int dialogueIndex = 0;
    public TextMeshProUGUI dialogueText;
    private string[] dialogueLines = new string[]
    {
        "Every day feels the same.",
        "Why go to work when it's just slaving away at a desk...",
        "*sigh*",
        "I want to go home.",
        "I've heard rumors about people losing themselves.",
        "Just...",
        "Being empty shells of their former selves.",
        "But they mutter about 'shadows' and 'always feeling watched' and 'things being where they shouldn't'.",
        "I heard her voice talking to me last night.",
        "She passed away 20 years ago.",
        "It felt so real, I could feel her hand on mine.",
        "...",
        "Is it finally time?"
    };

    public void Interact()
    {
        int firstLine;
        int endLine;

        if (GameManager.SceneCounter == 2)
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
