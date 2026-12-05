using UnityEngine;
using TMPro;

public class FriendPhoneCall : MonoBehaviour, IInteractable
{
    public TextMeshProUGUI dialogueText;
    public bool friendConvoStarted = false;

    // Update is called once per frame
    void Update()
    {
        if (GameManager.SceneCounter == 10 && friendConvoStarted == false)
        {
            dialogueText.text = "Press E To Pick Up Phone";
        }
    }

    public void Interact()
    {
        if (GameManager.SceneCounter == 10 && friendConvoStarted == false){
            friendConvoStarted = true;
            // play friend audio
            return;
        }
    }
}
