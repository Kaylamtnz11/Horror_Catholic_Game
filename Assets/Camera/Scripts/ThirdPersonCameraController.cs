using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCameraController : MonoBehaviour
{
    [SerializeField] private float _zoomSpeed = 2f;
    [SerializeField] private float _zoomLerpSpeed = 10f;
    [SerializeField] private float _minDist = 3f;
    [SerializeField] private float _maxDist = 15f;

    private PlayerInputActions _playerInput;
    private CinemachineCamera _cam;
    private CinemachineOrbitalFollow _orbital;
    private Vector2 _scrollDelta;

    private float _targetZoom;
    private float _currentZoom;

    private void Awake()
    {
        _cam = GetComponent<CinemachineCamera>();
        _orbital = _cam.GetComponent<CinemachineOrbitalFollow>();
    }

    private void OnEnable()
    {
        _playerInput = new PlayerInputActions();
        _playerInput.Enable();
        _playerInput.Camera.MouseZoom.performed += HandleMouseScroll;
    }

    void Start()
    {

        Cursor.lockState = CursorLockMode.Locked;

        if (_orbital != null)
        {
            _targetZoom = _currentZoom = _orbital.Radius;

        }

    }

    void Update()
    {
        HandleCameraZoom();
    }

    private void OnDisable()
    {
        if (_playerInput != null)
        {
            _playerInput.Camera.MouseZoom.performed -= HandleMouseScroll;
            _playerInput.Disable();
            _playerInput.Dispose();
            _playerInput = null;
        }
    }

    private void HandleMouseScroll(InputAction.CallbackContext context)
    {
        _scrollDelta = context.ReadValue<Vector2>();
        Debug.Log($"Mouse is scrolling. Value: {_scrollDelta}");
    }

    private void HandleCameraZoom()
    {
        if (_scrollDelta.y != 0 && _orbital != null)
        {
            _targetZoom = Mathf.Clamp(_orbital.Radius - _scrollDelta.y * _zoomSpeed, _minDist, _maxDist);
            _scrollDelta = Vector2.zero;
        }

        _currentZoom = Mathf.Lerp(_currentZoom, _targetZoom, Time.deltaTime * _zoomLerpSpeed);

        if (_orbital != null)
        {
            _orbital.Radius = _currentZoom;

        }
    }
}
