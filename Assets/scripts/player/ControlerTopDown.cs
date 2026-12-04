using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent (typeof(Rigidbody))]
public class ControlerTopDown : MonoBehaviour
{
    [SerializeField] private float _speed = 5;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private CameraChanger camChanger;
    Vector3 currentCamForward;
    Vector3 currentCamRight;

    private Vector3 _inputVector;

    // Initialisation interne + Création d'objets si prévu
    private void Awake()
    {
        if(_rb == null) { 
        _rb = GetComponent<Rigidbody>();
        }
        camChanger = FindAnyObjectByType<CameraChanger>();

        currentCamForward = camChanger.currentCamera.transform.forward;
        currentCamForward.y = 0;
        currentCamRight = camChanger.currentCamera.transform.right;
        currentCamRight.y = 0;

    }

    private void Update()
    {

        

        _inputVector = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        if(_inputVector == Vector3.zero ){
            currentCamForward = camChanger.currentCamera.transform.forward;
            currentCamForward.y = 0;
            currentCamRight = camChanger.currentCamera.transform.right;
            currentCamRight.y = 0;
        }

    }

    private void FixedUpdate()
    {

        // _rb.MovePosition(_rb.position + _inputVector);

        // _inputVector.Normalize();


        Vector3 boundedInputVector = Vector3.ClampMagnitude(_inputVector, 1f);


        Vector3 movement = boundedInputVector.z * currentCamForward;
        movement += boundedInputVector.x * currentCamRight;
        _rb.linearVelocity = movement.normalized  * _speed;

         

    }

}
