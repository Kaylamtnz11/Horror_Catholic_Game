using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCameraController : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField] private float _zoomSpeed = 2f;
    [SerializeField] private float _zoomLerpSpeed = 10f;
    [SerializeField] private float _minDist = 3f;
    [SerializeField] private float _maxDist = 15f;
    [SerializeField] private float _defaultDist = 7f;

    [Header("Mouse Settings")]
    [SerializeField] private bool _invertY = false;
    [SerializeField] private float _lookSensitivity = 1f;
    [SerializeField] private float _horizontalInput; // assign from Input Axis Controller
    [SerializeField] private float _verticalInput;
    [SerializeField] private InputActionAsset _cmDefault;

    private PlayerInputActions _playerInput;
    private CinemachineCamera _cam;
    private CinemachineOrbitalFollow _orbital;
    private Vector2 _scrollDelta;

    private float _targetZoom;
    private float _currentZoom;

    private InputAction _lookInput;

    private void Awake()
    {
        _cam = GetComponent<CinemachineCamera>();
        _orbital = _cam.GetComponent<CinemachineOrbitalFollow>();

        _lookInput = _cmDefault.FindActionMap("CM Default").FindAction("Look");
    }

    private void OnEnable()
    {
        _playerInput = new PlayerInputActions();
        _playerInput.Enable();
        _playerInput.Camera.MouseZoom.performed += HandleMouseScroll;

        _lookInput.Enable();
    }

    void Start()
    {

        Cursor.lockState = CursorLockMode.Locked;

        if (_orbital != null)
        {
            _orbital.Radius = _defaultDist;
            _targetZoom = _currentZoom = _orbital.Radius;

        }

    }

    void Update()
    {
        HandleCameraZoom();
        HandleCameraInversion();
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

        if (_lookInput != null)
        {
            _lookInput.Disable();
            _lookInput.Dispose();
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

    // This only works if the Cinemachine Input Action Controller Gain = 0 in
    // the ThirdPersonCamera
    private void HandleCameraInversion()
    {
        if (_lookInput != null)
        {
            Vector2 lookAxis = _lookInput.ReadValue<Vector2>();

            // Apply inversion toggle
            _verticalInput = lookAxis.y * (_invertY ? 1f : -1f);
            _horizontalInput = lookAxis.x;


            // Feed into Cinemachine orbital
            if (_orbital != null)
            {
                _orbital.HorizontalAxis.Value += _horizontalInput * _lookSensitivity * Time.deltaTime;
                _orbital.VerticalAxis.Value += _verticalInput * _lookSensitivity * Time.deltaTime;
            }
        }
    }
}
