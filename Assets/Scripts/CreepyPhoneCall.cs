using UnityEngine;
using TMPro;

public class CreepyPhoneCall : MonoBehaviour, IInteractable
{
    public TextMeshProUGUI dialogueText;
    public bool creepyConvoStarted = false;
    public AudioSource creepyCall;

    // Update is called once per frame
    void Update()
    {
        if (GameManager.SceneCounter == 8 && creepyConvoStarted == false)
        {
            dialogueText.text = "Press E To Pick Up Phone";
        }
    }

    public void Interact()
    {
        if (GameManager.SceneCounter == 8 && creepyConvoStarted == false){
            creepyConvoStarted = true;
            creepyCall.Play();
            return;
        }
    }
}
