using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    private PlayerStateMachine _playerStateMachine;
    [SerializeField] private Vector2 _movementInput;
    [SerializeField] private float _vertInput;
    [SerializeField] private float _horzInput;
    [SerializeField] private float _moveAmount;

    private PlayerInputActions _playerInput;

    private void OnEnable()
    {
        if (_playerInput == null)
        {
            _playerInput = new PlayerInputActions();

            _playerInput.Player.Move.performed += i => _movementInput = i.ReadValue<Vector2>();
            _playerInput.Player.Move.canceled += i => _movementInput = Vector2.zero;
        }
        _playerInput.Enable();
    }

    void Start()
    {
        _playerStateMachine = GetComponent<PlayerStateMachine>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovementInput();
    }

    private void HandleMovementInput()
    {
        _vertInput = _movementInput.y;
        _horzInput = _movementInput.x;

        _moveAmount = Mathf.Clamp01(Mathf.Abs(_vertInput) + Mathf.Abs(_horzInput));

        if (_moveAmount > 0f && _moveAmount <= 0.5f)
        {
            _moveAmount = 0.5f;
        }
        else if (_moveAmount > 0.5f && _moveAmount <= 1f)
        {
            _moveAmount = 1f;
        }
        else
        {
            _moveAmount = 0f;
        }

        _playerStateMachine.GetContext.SetMovementInputs(_vertInput, _horzInput, _moveAmount);
    }


}
