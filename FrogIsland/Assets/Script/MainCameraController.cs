using UnityEngine;
using UnityEngine.InputSystem;

public class MainCameraController : MonoBehaviour
{
    [SerializeField] private GameObject _mainCamera;
    [SerializeField] private float _sensibilidad = 0.1f;
    [SerializeField] private float _limiteVertical = 90f;

    private float _rotacionX;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _rotacionX = Mathf.DeltaAngle(0f, _mainCamera.transform.localEulerAngles.x);
    }

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mouse = Mouse.current.delta.ReadValue() * _sensibilidad;

        transform.Rotate(Vector3.up * mouse.x);

        _rotacionX = Mathf.Clamp(_rotacionX - mouse.y, -_limiteVertical, _limiteVertical);
        _mainCamera.transform.localRotation = Quaternion.Euler(_rotacionX, 0f, 0f);
    }
}
