using Godot;
using System;

[GlobalClass]
public abstract partial class State : Node
{
	protected Enemy _enemy;
	protected StateMachine _stateMachine;

	public void Init(Enemy e, StateMachine s)
	{
		_enemy = e;
		_stateMachine = s;
	}

	public virtual void Enter() {}
	public abstract void Process(double delta);
	public virtual void Exit() {}
}
