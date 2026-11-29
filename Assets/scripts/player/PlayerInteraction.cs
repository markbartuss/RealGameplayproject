using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public InputActionReference interact;
    private IInteractable currentInteractable;//player interaction refrence
    private Component interactObject; //object to interact with 
    
    private void OnEnable()
    {
        interact.action.Enable();
    }

    private void OnDisable()
    {
        interact.action.Disable();
    }

    private void Update()
    {
        if (interact.action.WasPressedThisFrame())// forgot to add null check so an error came every time i pressed interact button
        {
            if (currentInteractable == null || interactObject == null) // null checks as once chest was destroyed it remained as an interatable object
            {
                ClearInteracts();
                return;
            }

            currentInteractable.Interact();//this makes interact run on the closes interface with interact
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        IInteractable interactable = other.GetComponentInParent<IInteractable>();// sets current interactable to the collider the player is in

        if (interactable != null)
        {
            currentInteractable = interactable; // set the current one as the one that the closes with the interact interface
            interactObject = interactable as Component; // set the intractble as an obecjt that i can use

        }
    }

    private void OnTriggerExit(Collider other)// when player leave sets it to null so there is no interactable
    {
        IInteractable interactable = other.GetComponentInParent<IInteractable>();

        if (interactable == currentInteractable)
        {
            ClearInteracts();

        }
    }

    private void ClearInteracts() // clears the interacts by setting them null, uses it multiple times thats why its a method
    {
        currentInteractable = null;
        interactObject = null;
    }

}
