using UnityEngine;
using UnityEngine.InputSystem;

public class RunState : PlayerState
{
    public RunState(PlayerContext context, PlayerStateMachine.EPlayerState stateKey) : base(context, stateKey) { }

    private Vector3 _moveDir;
    private Vector3 _targetRotDir;


    #region Run State Management
    public override void EnterState()
    {
        Debug.Log($"Enter Run State");
    }

    public override void ExitState()
    {
        Context.PlayerRb.linearVelocity = Vector3.zero;
    }

    public override void FixedUpdateState()
    {
        HandleMovement();
        HandleRotation();
        HandleAnimations();
        Context.PlayerRb.angularVelocity = Vector3.zero;
    }

    public override PlayerStateMachine.EPlayerState GetNextState()
    {
        if (Context.MoveAmount < 0.1f)
        {
            return PlayerStateMachine.EPlayerState.Idle;
        }
        return StateKey;
    }
    #endregion 


    #region Run Logic
    private void HandleMovement()
    {
        _moveDir = Context.PlayerCameraTransform.forward * Context.VertInput;
        _moveDir += Context.PlayerCameraTransform.right * Context.HorzInput;
        _moveDir.y = 0;
        _moveDir.Normalize();

        Context.PlayerRb.MovePosition(Context.PlayerRb.position + _moveDir * Context.PlayerSpeed * Time.fixedDeltaTime);
    }

    private void HandleRotation()
    {
        _targetRotDir = Vector3.zero;
        _targetRotDir = Context.PlayerCameraTransform.forward * Context.VertInput;
        _targetRotDir += Context.PlayerCameraTransform.right * Context.HorzInput;
        _targetRotDir.y = 0;
        _targetRotDir.Normalize();

        if (_targetRotDir == Vector3.zero)
        {
            _targetRotDir = Context.PlayerRb.transform.forward;
        }

        Quaternion newRot = Quaternion.LookRotation(_targetRotDir);
        Quaternion targetRot = Quaternion.Slerp(Context.PlayerRb.transform.rotation, newRot, Context.PlayerRotSpeed * Time.fixedDeltaTime);
        Context.PlayerRb.transform.rotation = targetRot;
    }

    public void HandleAnimations()
    {
        Context.PlayerAnimatorManager.UpdateAnimationMovementParameters(0, Context.MoveAmount);
    }
    #endregion





    public override void UpdateState() { }

    public override void OnTriggerEnter(Collider other) { }

    public override void OnTriggerExit(Collider other) { }

    public override void OnTriggerStay(Collider other) { }


}
