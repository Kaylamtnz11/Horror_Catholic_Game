using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerContext
{
    private Transform _playerCameraTransform;
    private Rigidbody _rb;
    private float _speed;
    private float _rotSpeed;
    private Animator _animator;
    private PlayerAnimatorManager _playerAnimatorManager;

    private float _vertInput;
    private float _horzInput;
    private float _moveAmount;


    public PlayerContext(Transform playerCameraTransform, Rigidbody rb, float speed, float rotSpeed, Animator animator, PlayerAnimatorManager playerAnimatorManager)
    {
        _playerCameraTransform = playerCameraTransform;
        _rb = rb;
        _speed = speed;
        _rotSpeed = rotSpeed;
        _animator = animator;
        _playerAnimatorManager = playerAnimatorManager;
    }

    public void SetMovementInputs(float vertInput, float horzInput, float moveAmount)
    {
        _vertInput = vertInput;
        _horzInput = horzInput;
        _moveAmount = moveAmount;
    }

    public Transform PlayerCameraTransform => _playerCameraTransform;
    public Rigidbody PlayerRb => _rb;
    public float PlayerSpeed => _speed;
    public float PlayerRotSpeed => _rotSpeed;
    public Animator PlayerAnimator => _animator;
    public PlayerAnimatorManager PlayerAnimatorManager => _playerAnimatorManager;
    public float VertInput => _vertInput;
    public float HorzInput => _horzInput;
    public float MoveAmount => _moveAmount;



}
