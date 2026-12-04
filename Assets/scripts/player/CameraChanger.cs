using UnityEngine;

public class CameraChanger : MonoBehaviour
{
    [SerializeField] public Camera currentCamera;

    private void Start()
    {
        currentCamera.gameObject.SetActive(true);
    }
    private void OnTriggerEnter(Collider other)
    {
        SwitchCamera switcher;
        if (other.TryGetComponent<SwitchCamera>(out switcher))
        {
            currentCamera.gameObject.SetActive(false);
            currentCamera = switcher.switchCam();
            currentCamera.gameObject.SetActive(true);

        }


    }

}
