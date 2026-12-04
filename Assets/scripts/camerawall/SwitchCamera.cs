using UnityEngine;

public interface CamSwitch
{
    Camera switchCam();
}

public class SwitchCamera : MonoBehaviour, CamSwitch
{
    [SerializeField] private Camera cam;

    void Start()
    {
        cam.gameObject.SetActive(false);

    }
    public Camera switchCam()
    {
       return cam;
    }


}
