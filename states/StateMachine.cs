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

		State start = GetNode<State>(startState);
        ChangeState(startState);
    }

    private void ChangeState(string path)
    {
        State newState = GetNode<State>(path);
        Change(newState);
    }

    private void Change(State state)
    {
        if (state == null || state == CurrentState) return;

        if (CurrentState != null) CurrentState.Exit();
        CurrentState = state;
        CurrentState.Enter();
    }
}
