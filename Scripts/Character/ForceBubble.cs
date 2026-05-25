using Godot;
using System;

public partial class ForceBubble : Area2D
{
    [Export] private Timer ActiveTimer;
    [Export] private CollisionShape2D Collision;
    public bool Activated { get; private set; } = false;

    public override void _Ready()
    {
        DisableBubble();
    }

    public void _on_body_entered(Node2D body)
    {
        if(body is Enemy enemy)
        {
            enemy.Die();
        }
    }

    public void _on_active_timer_timeout()
    {
        DisableBubble();
    }

    public void ActivateBubble()
    {
        if (!Activated)
        {
            Activated = true;
            ActiveTimer.Start();
            Visible = true;
            Collision.Disabled = false;
        }
       
    }

    private void DisableBubble()
    {
        Activated = false;
        Visible = false;
        Collision.Disabled = true;
    }
}
