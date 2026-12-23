using Godot;
using System;

[GlobalClass]
public partial class StateMachine : Node
{
	[Export]
	private string startState = "Single";
	public State CurrentState {get; private set;}
	private Enemy _enemy;

    public override void _Ready()
    {
        _enemy = GetParentOrNull<Enemy>();

		foreach (Node s in GetChildren())
        {
            if (s is State state) state.Init(_enemy, this);
        }

        ChangeState(startState);
    }

    public override void _PhysicsProcess(double delta)
    {
        // Обновляем текущее состояние
        if (CurrentState != null) CurrentState.Process(delta);
    }


    public void ChangeState(string path)
    {
        State newState = GetNode<State>(path);
        Change(newState);
    }

    public void Change(State state)
    {
        if (state == null || state == CurrentState) return;

        if (CurrentState != null) CurrentState.Exit();
        CurrentState = state;
        CurrentState.Enter();
    }
}
