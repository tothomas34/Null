using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;


public interface Interact
{
    void open(List<Recuperable> inventory);
}

public class door : MonoBehaviour, Interact
{

    [SerializeField] private GameObject key_GameObject;
    private Recuperable key;

    bool isOpen = false;

    private void Start()
    {
        if (key_GameObject.TryGetComponent<Recuperable>(out key)) ;


    }

    public void open(List<Recuperable> inventory)
    {

        Debug.Log(((MonoBehaviour)key).gameObject.GetEntityId());

        if (inventory.Contains(key))
        {
            Debug.Log("KEYY");

        }

        
        for (int i = 0; i < inventory.Count; i++)
        {
          Debug.Log(((MonoBehaviour)inventory[i]).gameObject.GetEntityId());
        }


            if (isOpen && inventory.Contains(key))
        {
            Debug.Log("door closed"); 
            transform.position = new Vector3(transform.position.x, transform.position.y - 10, transform.position.z);
            isOpen = !isOpen;

        }
        else if (!isOpen && inventory.Contains(key))
        {
            Debug.Log("door open");
            transform.position = new Vector3(transform.position.x, transform.position.y + 10, transform.position.z);
            isOpen = !isOpen;


        }

    }

}
