using UnityEngine;

public class PlayerAnimatorManager : MonoBehaviour
{
    PlayerStateMachine _playerStateMachine;


    void Awake()
    {
        _playerStateMachine = GetComponent<PlayerStateMachine>();
    }
    public void UpdateAnimationMovementParameters(float horzVal, float vertVal)
    {
        _playerStateMachine.GetContext.PlayerAnimator.SetFloat("Horizontal", horzVal);
        _playerStateMachine.GetContext.PlayerAnimator.SetFloat("Vertical", vertVal);

    }
}
