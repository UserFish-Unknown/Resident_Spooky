using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractorTMPversion : MonoBehaviour
{
    public TextMeshProUGUI InteractText;
    public Transform InteractorSource;
    public float InteractRange;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InteractText.text = "Press E To Interact";
        InteractText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        Ray r = new Ray(InteractorSource.position, InteractorSource.forward);
        if(Physics.Raycast(r, out RaycastHit hitInfo, InteractRange)){
            if(hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObj))
            {
                InteractText.gameObject.SetActive(true);
                if(Keyboard.current.eKey.wasPressedThisFrame){
                    interactObj.Interact();
                }
                return;
            }
        }
        InteractText.gameObject.SetActive(false);
    }
}
