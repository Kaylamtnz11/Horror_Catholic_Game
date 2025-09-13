using System;
using System.Xml.Serialization;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : StateManager<PlayerStateMachine.EPlayerState>
{
    public enum EPlayerState
    {
        Idle,
        Run,
    }

    [SerializeField] private Transform _playerCameraTransform;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _rotSpeed = 10f;
    [SerializeField] private Animator _animator;
    [SerializeField] private PlayerAnimatorManager _playerAnimatorManager;

    private PlayerContext _context;



    #region State Machine Setup
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
        _playerAnimatorManager = GetComponent<PlayerAnimatorManager>();

        ValidateContraints();

        _context = new PlayerContext(_playerCameraTransform, _rb, _speed, _rotSpeed, _animator, _playerAnimatorManager);

        InitializeStates();
    }

    public void InitializeStates()
    {
        States.Add(EPlayerState.Idle, new IdleState(_context, EPlayerState.Idle));
        States.Add(EPlayerState.Run, new RunState(_context, EPlayerState.Run));
        CurrentState = States[EPlayerState.Idle];
    }

    private void ValidateContraints()
    {
        Assert.IsNotNull(_playerCameraTransform, "Player Camera Transform is not assigned!");
        Assert.IsNotNull(_rb, "Rigidbody is not assigned!");
        Assert.IsNotNull(_speed, "Speed is not assigned!");
        Assert.IsNotNull(_animator, "Animator is not assigned!");
        Assert.IsNotNull(_playerAnimatorManager, "Player Animator Manager is not assigned!");
    }
    #endregion

    public PlayerContext GetContext => _context;







}
