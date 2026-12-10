using UnityEngine;
using TMPro;
using System.Threading;

public class CheckStreetEvent : MonoBehaviour
{
    [SerializeField] private BossPhoneDialogue bossPhoneDialogue;
    [SerializeField] private CreepyPhoneCall creepyPhoneCall;
    [SerializeField] private FriendPhoneCall friendPhoneCall;
    [SerializeField] private ChildDialogue childDialogue;

    public Rigidbody player;
    public bool takeOutTrash = false;
    public TextMeshProUGUI dialogueText; // condition text
    public GameObject barrierParent;
    public AudioSource phoneCallSound;
    public GameObject lightParent;
    public GameObject shadow;

    void Start()
    {
        barrierParent.transform.GetChild(0).gameObject.SetActive(false);
        barrierParent.transform.GetChild(1).gameObject.SetActive(false);
        barrierParent.transform.GetChild(2).gameObject.SetActive(false);
        barrierParent.transform.GetChild(5).gameObject.SetActive(false);
        barrierParent.transform.GetChild(6).gameObject.SetActive(false);
        barrierParent.transform.GetChild(7).gameObject.SetActive(false);
        barrierParent.transform.GetChild(8).gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {        
        // Check if the player is in the street to get the phone call event to trigger
        if (GameManager.SceneCounter == 6 && player.transform.localPosition.x > 30f && player.transform.localPosition.x < 30.5f)
        {
            phoneCallSound.Play();
        } else if (GameManager.SceneCounter == 6 && player.transform.localPosition.x > 33f && player.transform.localPosition.x < 38f){
            dialogueText.gameObject.SetActive(true);
            dialogueText.text = "Oh shit, it's the boss.";
        } else if (GameManager.SceneCounter == 6 && player.transform.localPosition.x > 40f && bossPhoneDialogue.ConvoFinished == false)
        {
            dialogueText.gameObject.SetActive(false);
            barrierParent.transform.GetChild(1).gameObject.SetActive(true);
            barrierParent.transform.GetChild(2).gameObject.SetActive(true);
        } else if (GameManager.SceneCounter == 6 && player.transform.localPosition.x > 40f && bossPhoneDialogue.ConvoFinished == true)
        {
            barrierParent.transform.GetChild(1).gameObject.SetActive(false);
            barrierParent.transform.GetChild(2).gameObject.SetActive(false);
            barrierParent.transform.GetChild(5).gameObject.SetActive(false);
        } 
        
        // plays creepy phone call during second night
        if (GameManager.SceneCounter == 8 && player.transform.localPosition.x < 117.5f && player.transform.localPosition.x > 117f)
        {
            phoneCallSound.Play();
        } else if (GameManager.SceneCounter == 8 && player.transform.localPosition.x < 112f && creepyPhoneCall.creepyConvoStarted == false){
            barrierParent.transform.GetChild(6).gameObject.SetActive(true);
            barrierParent.transform.GetChild(7).gameObject.SetActive(true);
        } else if (GameManager.SceneCounter == 8 && player.transform.localPosition.x < 112f && creepyPhoneCall.creepyConvoStarted == true){
            barrierParent.transform.GetChild(6).gameObject.SetActive(false);
        } 
        
        // Check if the player is in the street and hasn't taken out the trash yet for day three
        if (GameManager.SceneCounter == 10 && player.transform.localPosition.x > 10f && takeOutTrash == false)
        {
            dialogueText.gameObject.SetActive(true);
            dialogueText.text = "I should take out the trash before I leave for work.";
            barrierParent.transform.GetChild(0).gameObject.SetActive(true);
        } else if (GameManager.SceneCounter == 10 && player.transform.localPosition.x < 10f && takeOutTrash == false){
            dialogueText.gameObject.SetActive(false);
        } else if (GameManager.SceneCounter == 10 && player.transform.localPosition.x > 10f && player.transform.localPosition.x < 10.5f && takeOutTrash == true)
        {
            dialogueText.gameObject.SetActive(false);
            barrierParent.transform.GetChild(0).gameObject.SetActive(false);
        } else if (GameManager.SceneCounter == 10 && player.transform.localPosition.x > 30f && player.transform.localPosition.x < 30.5f)
        {
            phoneCallSound.Play();
        }
        
        if (GameManager.SceneCounter == 10 && player.transform.localPosition.x > 40f && friendPhoneCall.friendConvoStarted == false)
        {
            barrierParent.transform.GetChild(8).gameObject.SetActive(true);
            barrierParent.transform.GetChild(2).gameObject.SetActive(true);
            barrierParent.transform.GetChild(5).gameObject.SetActive(true);
        } else if (GameManager.SceneCounter == 10 && player.transform.localPosition.x > 40f && friendPhoneCall.friendConvoStarted == true)
        {
            barrierParent.transform.GetChild(8).gameObject.SetActive(false);
            barrierParent.transform.GetChild(5).gameObject.SetActive(false);
        }

        // all lights go out on fourth night and shadow appears
        if (GameManager.SceneCounter == 16 && player.transform.localPosition.x < 70f && player.transform.localPosition.x > 30f)
        {
            lightParent.gameObject.SetActive(false);
        } else if (GameManager.SceneCounter == 16 && player.transform.localPosition.x < 30f && player.transform.localPosition.x > 15f)
        {
            lightParent.gameObject.SetActive(true);
            shadow.gameObject.SetActive(true);
            shadow.transform.position = new Vector3(-87.5f, 1.6f, 21.2f);
        } else if (GameManager.SceneCounter == 16 && player.transform.localPosition.x < 5 && player.transform.localPosition.z > 7 && player.transform.localPosition.z < 25)
        {
            shadow.gameObject.SetActive(false);
        }

        // shadow follows player on fifth day
        if (GameManager.SceneCounter == 18)
        {
            shadow.gameObject.SetActive(true);
            shadow.GetComponent<BoxCollider>().enabled = true;
            if (player.transform.localPosition.x > 14 && player.transform.localPosition.x < 40)
                shadow.transform.position = new Vector3(-36.5f, 1.6f, 29.5f);
            else if (player.transform.localPosition.x > 40 && player.transform.localPosition.x < 68)
                shadow.transform.position = new Vector3(7.57f, 1.6f, 31.83f);
            else if (player.transform.localPosition.x > 68 && player.transform.localPosition.x < 130)
                shadow.transform.position = new Vector3(21.5f, 1.6f, -5.8f);
            else if (player.transform.localPosition.x > 130)
                shadow.transform.position = new Vector3(53.9f, 1.6f, 26.3f);            
        }

        if (GameManager.SceneCounter == 20 && childDialogue.ConvoFinished == false)
        {
            shadow.gameObject.SetActive(true);
            shadow.GetComponent<BoxCollider>().enabled = false;
            shadow.transform.position = new Vector3(42f, 1.6f, 2.54f);
            barrierParent.transform.GetChild(6).gameObject.SetActive(true);
        } else if (GameManager.SceneCounter == 20 && childDialogue.ConvoFinished == true)
        {
            barrierParent.transform.GetChild(6).gameObject.SetActive(false);
            shadow.gameObject.SetActive(false);
        }
    }
}
