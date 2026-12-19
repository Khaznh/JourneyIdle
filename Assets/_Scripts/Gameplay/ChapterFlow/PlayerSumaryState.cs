using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSumaryState : State
{
    public PlayerSumaryState(Entity entity, FSM fsm) : base(entity, fsm)
    {
    }

    public override void EnterState()
    {
        base.EnterState();

        GameCameraController.Instance.stopCamera = true;
    }

    public override void UpdateLogic()
    {
        base.UpdateLogic();

        if (GetTimeInState() > 4.5f)
        {
            FlowManager.Instance.ChangeScene("MenuScene");
        }
    }
}
