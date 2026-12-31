using Godot;
using System;

public class Player : Character {
    [Export] private NodePath _cameraPath; 
    private PlayerCamera _camera;

    // Declare member variables here. Examples:
    // private int a = 2;
    // private string b = "text";

    // Called when the node enters the scene tree for the first time.
    public override void _Ready() {
        Input.MouseMode = Input.MouseModeEnum.Captured;
        this.IsPlayable = true;
        this.IsLeader = true;
        this.IsAlive = true;

        if (_cameraPath != null && !_cameraPath.IsEmpty()) 
            _camera = GetNode<PlayerCamera>(_cameraPath);
    }

    //  // Called every frame. 'delta' is the elapsed time since the previous frame.
    //  public override void _Process(float delta)
    //  {
    //      
    //  }
    public override void _PhysicsProcess(float delta) {
        Vector3 direction = GetWalkingDirectionXZ();
        MovementMode mode = GetMovementModeByAction();

        CalculateHorizontalMovement(direction, mode);

        Velocity = MoveAndSlide(Velocity, Vector3.Up);
    }
    public override void _UnhandledInput(InputEvent @event) {
        if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured) {
            _camera.LookAround(motion.Relative);
        }
    }



    private Vector3 GetWalkingDirectionXZ() {
        float x = Input.GetActionStrength("move_right") - Input.GetActionStrength("move_left");
        float z = Input.GetActionStrength("move_back") - Input.GetActionStrength("move_forward");
        return new Vector3(x, 0f, z).Normalized();
    }
    private MovementMode GetMovementModeByAction() {
        bool crouching = Input.IsActionPressed("crouch");
        bool running = Input.IsActionPressed("sprint");
        
        if (running) return MovementMode.Sprint;
        else if (crouching) return MovementMode.Crouch;
        else return MovementMode.Walk; 
    }
}

