using UnityEngine;
using TMPro;

public class TakeOutTrash : MonoBehaviour, IInteractable
{
    [SerializeField] private CheckStreetEvent checkStreetEvent;
    public TextMeshProUGUI dialogueText;
    public GameObject garbageParent;
    public AudioSource trashAudioSource;

    void Update()
    {
        // Disable the colliders for the trash objects at the start of the scene
        if (GameManager.SceneCounter == 10 && checkStreetEvent.takeOutTrash == false)
        {
            dialogueText.text = "Press E To Throw Out Trash";
            garbageParent.transform.GetChild(3).GetComponent<CapsuleCollider>().enabled = false;
            garbageParent.transform.GetChild(4).GetComponent<CapsuleCollider>().enabled = false;
            garbageParent.transform.GetChild(5).GetComponent<CapsuleCollider>().enabled = false;
        }
    }

    public void Interact()
    {
        // takes out trash in order to get the phone call event to trigger
        if (GameManager.SceneCounter == 10 && checkStreetEvent.takeOutTrash == false)
        {
            checkStreetEvent.takeOutTrash = true;
            trashAudioSource.Play();
            dialogueText.text = "Press E To Interact";
            garbageParent.transform.GetChild(0).GetComponent<BoxCollider>().enabled = false;
            garbageParent.transform.GetChild(1).GetComponent<BoxCollider>().enabled = false;
            garbageParent.transform.GetChild(2).GetComponent<BoxCollider>().enabled = false;
            garbageParent.transform.GetChild(3).GetComponent<CapsuleCollider>().enabled = true;
            garbageParent.transform.GetChild(4).GetComponent<CapsuleCollider>().enabled = true;
            garbageParent.transform.GetChild(5).GetComponent<CapsuleCollider>().enabled = true;
        }
    }
    
}
