using UnityEngine;

public class IdleState : PlayerState
{
    public IdleState(PlayerContext context, PlayerStateMachine.EPlayerState stateKey) : base(context, stateKey) { }



    #region Idle State Management
    public override void EnterState()
    {
        Debug.Log($"Enter Idle State");
        HandleAnimations();
    }

    public override void ExitState()
    {
        HandleAnimations();
    }

    public override PlayerStateMachine.EPlayerState GetNextState()
    {
        if (Context.MoveAmount == 1f)
        {
            return PlayerStateMachine.EPlayerState.Run;
        }
        return StateKey;
    }
    #endregion



    #region Idle Logic
    private void HandleAnimations()
    {
        Context.PlayerAnimatorManager.UpdateAnimationMovementParameters(0, 0);
    }
    #endregion



    public override void UpdateState() { }

    public override void FixedUpdateState() { }

    public override void OnTriggerEnter(Collider other) { }

    public override void OnTriggerExit(Collider other) { }

    public override void OnTriggerStay(Collider other) { }


}
