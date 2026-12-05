using UnityEngine;

public class ChangeSkybox : MonoBehaviour
{

    public Material daySkybox;
    public Material nightSkybox;
    public Light directionalLight;
    public GameObject lamppostParent;
    public GameObject NPCParent;
    public GameObject barrierParent;
    public AudioSource audio1;
    public AudioSource audio2;
    public AudioSource audio3;
    public AudioSource audio4;
    public AudioSource audio5;
    public AudioSource audio6;

    void Start()
    {
        if (GameManager.SceneCounter % 4 == 0)
        {
            barrierParent.transform.GetChild(4).gameObject.SetActive(false);
            barrierParent.transform.GetChild(3).gameObject.SetActive(true);
            RenderSettings.skybox = nightSkybox;
            directionalLight.enabled = false;
            lamppostParent.SetActive(true);
            NPCParent.SetActive(false);
            audio1.Stop();
            audio2.Stop();
            audio3.Play();
            if (GameManager.SceneCounter == 4) // first night
            {
                lamppostParent.transform.GetChild(1).GetComponent<LightFlicker>().enabled = true;
                lamppostParent.transform.GetChild(3).GetComponent<LightFlicker>().enabled = true;
                lamppostParent.transform.GetChild(6).GetComponent<LightFlicker>().enabled = true;
                lamppostParent.transform.GetChild(7).GetComponent<LightFlicker>().enabled = true;
                lamppostParent.transform.GetChild(9).GetComponent<LightFlicker>().enabled = true;
            } 
            else
            {
                lamppostParent.transform.GetChild(1).GetComponent<LightFlicker>().enabled = false;
                lamppostParent.transform.GetChild(3).GetComponent<LightFlicker>().enabled = false;
                lamppostParent.transform.GetChild(6).GetComponent<LightFlicker>().enabled = false;
                lamppostParent.transform.GetChild(7).GetComponent<LightFlicker>().enabled = false;
                lamppostParent.transform.GetChild(9).GetComponent<LightFlicker>().enabled = false;
            }

            if (GameManager.SceneCounter == 20)
            {
                audio3.Stop();
                audio4.Stop();
                audio5.Stop();
                audio6.Stop();
            }
        }
        else
        {
            barrierParent.transform.GetChild(4).gameObject.SetActive(true);
            barrierParent.transform.GetChild(3).gameObject.SetActive(false);
            RenderSettings.skybox = daySkybox;
            directionalLight.enabled = true;
            lamppostParent.SetActive(false);
            audio3.Stop();
            // sets specific NPCs to active based on the scene counter
            if (GameManager.SceneCounter == 2) // first day
            {
                audio1.Stop();
                audio2.Play();
                NPCParent.transform.GetChild(6).gameObject.SetActive(true);
                NPCParent.transform.GetChild(5).gameObject.SetActive(true);
                NPCParent.transform.GetChild(7).gameObject.SetActive(true);
            }
            else if (GameManager.SceneCounter == 6) // second day
            {
                audio1.Play();
                audio2.Play();
                NPCParent.transform.GetChild(0).gameObject.SetActive(true);
                NPCParent.transform.GetChild(1).gameObject.SetActive(true);
                NPCParent.transform.GetChild(2).gameObject.SetActive(true);
                NPCParent.transform.GetChild(3).gameObject.SetActive(true);
                NPCParent.transform.GetChild(4).gameObject.SetActive(true);
                NPCParent.transform.GetChild(7).gameObject.SetActive(true);
            }
            else if (GameManager.SceneCounter == 10) // third day
            {
                audio1.Play();
                audio2.Play();
                NPCParent.transform.GetChild(6).gameObject.SetActive(true);
                NPCParent.transform.GetChild(0).gameObject.SetActive(true);
                NPCParent.transform.GetChild(1).gameObject.SetActive(true);
                NPCParent.transform.GetChild(2).gameObject.SetActive(true);
                NPCParent.transform.GetChild(3).gameObject.SetActive(true);
                NPCParent.transform.GetChild(4).gameObject.SetActive(true);
                NPCParent.transform.GetChild(7).gameObject.SetActive(true);
            }
            else if (GameManager.SceneCounter == 14) // fourth day
            {
                audio1.Stop();
                audio2.Play();
                NPCParent.transform.GetChild(7).gameObject.SetActive(true);
            }
            else if (GameManager.SceneCounter == 18) // fifth day
            {
                audio1.Stop();
                audio2.Stop();
                audio4.Stop();
                audio5.Stop();
                audio6.Stop();
            }
        }
    }
}
