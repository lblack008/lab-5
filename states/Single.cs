using Godot;
using System;

public partial class Single : State
{
	public override void Enter()
	{
		GD.Print("Enter Single State");
		_enemy.Stop();
	}

	public override void Exit()
	{
		GD.Print("Exit Single State");
	}

    public override void Process(double delta)
    {
        if (_enemy.VComponent.CanDamage())
		{
			_stateMachine.ChangeState("Chase");
			return;
		}

		if (_enemy.GetPatrolPoints().Count > 0) _stateMachine.ChangeState("Patrol");
    }
}
