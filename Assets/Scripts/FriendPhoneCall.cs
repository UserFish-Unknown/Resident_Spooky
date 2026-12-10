using UnityEngine;
using TMPro;
using Unity.AppUI.UI;

public class FriendPhoneCall : MonoBehaviour, IInteractable
{
    public TextMeshProUGUI dialogueText;
    public bool friendConvoStarted = false;
    public AudioSource friendCall1;
    public AudioSource friendCall2;
    int dialogueIndex = 1;

    // Update is called once per frame
    void Update()
    {
        if (GameManager.SceneCounter == 10 && friendConvoStarted == false && dialogueIndex == 1)
        {
            dialogueText.text = "Press E To Pick Up Phone";
        }
    }

    public void Interact()
    {
        if (GameManager.SceneCounter == 10 && friendConvoStarted == false && dialogueIndex == 1){
            friendCall1.Play();
            dialogueText.text = "Press E To Respond";
        } else if (dialogueIndex == 2)
        {
            friendCall2.Play();
            friendConvoStarted = true;
            dialogueText.text = "Press E To Interact";
            return;
        }
        dialogueIndex++;
    }
}
