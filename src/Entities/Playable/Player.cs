using Godot;
using System;
using System.Linq;

public class Player : Character {
    [Export] private NodePath _cameraPath; 
    private PlayerCamera _camera;

    // Declare member variables here. Examples:
    // private int a = 2;
    // private string b = "text";

    // Called when the node enters the scene tree for the first time.
    protected override void Die() {
        if (!IsAlive) return;
        Player canFoundNextLeader = GetNextLeadership();
        if (canFoundNextLeader == null) return; // TODO: GAME OVER


        base.Die();

    }

    public override void _Ready() {
        AddToGroup("players");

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
        if (_camera == null) {
            GD.Print("Camera is null");
            return;
        }
        Vector3 direction = GetDirectionFromCamera();        
        MovementMode mode = GetMovementModeByAction();

        CalculateHorizontalMovement(direction, mode);

        if (IsJumping()) {
            WantJump = true;    
        }

        CalculateVerticalMovement(delta);

        Velocity = MoveAndSlide(Velocity, Vector3.Up);
    }
    public override void _UnhandledInput(InputEvent @event) {
        if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured) {
            _camera.LookAround(motion.Relative);    
        }
        if (@event is InputEventKey key && key.Pressed && Input.MouseMode == Input.MouseModeEnum.Captured) TakeDamage(100f);
    }

    private Vector3 GetMovementInputXZ() {
        float x = Input.GetActionStrength("move_right") - Input.GetActionStrength("move_left");
        float z = Input.GetActionStrength("move_forward") - Input.GetActionStrength("move_back");
        return new Vector3(x, 0f, z).Normalized();
    }
   
    private MovementMode GetMovementModeByAction() {
        bool crouching = Input.IsActionPressed("crouch");
        bool running = Input.IsActionPressed("sprint");
        
        if (running) return MovementMode.Sprint;
        else if (crouching) return MovementMode.Crouch;
        else return MovementMode.Walk; 
    }

    private bool IsJumping() => Input.IsActionJustPressed("jump");
    private Vector3 GetDirectionFromCamera() {
        Vector3 movement = GetMovementInputXZ();

        Vector3 cameraVectorForward = _camera.GetCameraForward();
        Vector3 cameraVectorRight = _camera.GetCameraRight();
        // --- Pega o ponto onde a câmera está olhando

        cameraVectorForward.y = 0f;
        cameraVectorForward = cameraVectorForward.Normalized();
        cameraVectorForward *= movement.z;

        cameraVectorRight.y = 0;
        cameraVectorRight = cameraVectorRight.Normalized();
        cameraVectorRight *= movement.x;

        Vector3 direction = cameraVectorForward + cameraVectorRight;
        return direction.Normalized();
    }

// ----------
    
    private Player GetNextLeadership() {
        foreach (Node node in GetTree().GetNodesInGroup("players")) {
            if (node is Player player && player.IsPlayable && player.IsAlive && player.IsNextLeader) {
                return player;
            }
        }
        return null;
    }
}

