using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ColliderDetector : MonoBehaviour
{
    bool can_interact = false;

    public List<Recuperable> inventory = new List<Recuperable>();
    List<Interact> reachableInteract = new List<Interact>();
     
    private void OnTriggerEnter(Collider other)
    {
        Interact interact;
        Recuperable recuperable;

        if (other.TryGetComponent<Interact>(out interact)) {
            reachableInteract.Add(interact);
            can_interact = true;
        }

        if (other.TryGetComponent<Recuperable>(out recuperable))
        {
            inventory.Add(recuperable);
            recuperable.die();

        }


    }

    private void OnTriggerExit(Collider other)
    {
        Interact interact;
        if (other.TryGetComponent<Interact>(out interact)) {
            reachableInteract.Remove(interact);
            can_interact = false;
            interact = null;
        }
    }
    private void Update()
    {
        if(reachableInteract != null && Input.GetKeyDown(KeyCode.E))
        {
            for (int i = 0; i < reachableInteract.Count; i++)
            {
                reachableInteract[i].open(inventory);
            }
        }
    }

}
