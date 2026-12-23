using Godot;
using System;

public partial class Patrol : State
{
	private Godot.Collections.Array<Vector3> _points;
	private int _currentPoint;

    public override void Enter()
	{
		GD.Print("Enter Patrol State");

		Godot.Collections.Array<Node3D> tmp = _enemy.GetPatrolPoints();

        // Сохраняем глобальные позиции точек
        _points = new Godot.Collections.Array<Vector3>();

        for (int i = 0; i < tmp.Count; i++)
        {
            _points.Add(tmp[i].GlobalPosition);
        }

		_currentPoint = 0;
	}

    public override void Exit()
    {
        GD.Print("Exit Patrol State");
    }

    public override void Process(double delta)
    {
        if (_enemy.VComponent.CanDamage())
		{
			_stateMachine.ChangeState("Chase");
			return;
		}

		if (_points.Count == 0) 
		{
			_stateMachine.ChangeState("Single");
			return;
		}

		Vector3 targetPosition = _points[_currentPoint];
		Vector3 direction = targetPosition - _enemy.GlobalPosition;
        direction.Y = 0;
		float dist = direction.Length();

		if (dist <= _enemy.StopRadius) {
			_enemy.Stop();
			_currentPoint++;
			if (_currentPoint >= _points.Count) _currentPoint = 0;
			return;
		}

		_enemy.Move(targetPosition, _enemy.PatrolSpeed);
    }

}
