using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactable_range;
    public GameObject interaction_icon;
    public PlyActions actions;
    
    
    private void Awake()
    {
        actions = new PlyActions();
    }

    private void OnEnable()
    {
        actions.Player.Enable();
        actions.Player.Interact.performed += OnInteract;
    }

    private void OnDisable()
    {
        actions.Player.Disable();
        actions.Player.Interact.performed -= OnInteract;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactable_range = null;
        interaction_icon.SetActive(false);
    }

    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            interactable_range?.Interact();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable) && interactable.CanInteract())
        {
            interactable_range = interactable;
            interaction_icon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable) && interactable == interactable_range)
        {
            interactable_range = null;
            interaction_icon.SetActive(false);
        }
    }
}
