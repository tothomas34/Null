using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;


public interface Recuperable
{
    void die();
}

public class cle : MonoBehaviour, Recuperable
{
    public void die()
    {
        gameObject.SetActive(false);
    }

}
