using Godot;

public class Player : Character {
    [Export] private readonly NodePath _cameraPath; 
    
    private PlayerCamera _camera;

    
    [Signal]
    public delegate void Died(Player player);

    public bool IsLeader { get; private set; } = false; 
    [Export] public bool IsNextLeader { get; private set; } = false;
    public override void _Ready() {
        if (_cameraPath != null && !_cameraPath.IsEmpty()) 
            _camera = GetNode<PlayerCamera>(_cameraPath);
    
        if (_camera == null) {
            GD.Print("Camera is null");
            return;
        }
        
        AddToGroup("Players");
        IsPlayable = true;

        PlayerInput.CaptureMouse();

        }

    public override void _PhysicsProcess(float delta) {
        if (!IsAlive || !IsPlayable || !IsLeader) return;

        Vector3 direction = _camera.GetDirectionFromCamera(PlayerInput.GetMoveDirection());        
        
        MovementMode mode;
        if (PlayerInput.IsRunning()) mode = MovementMode.Sprint;
        else if (PlayerInput.IsCrouching()) mode = MovementMode.Crouch;
        else mode = MovementMode.Walk;

        CalculateHorizontalMovement(direction, mode);

        WantJump = PlayerInput.IsJumping();    

        CalculateVerticalMovement(delta);

        Velocity = MoveAndSlide(Velocity, Vector3.Up);
    }
    public override void _UnhandledInput(InputEvent @event) {
        if (@event is InputEventMouseMotion motion && PlayerInput.IsMouseCaptured()) {
            _camera.LookAround(motion.Relative);    
        }
        if (@event is InputEventKey key && key.Pressed && PlayerInput.IsMouseCaptured()) TakeDamage(100f);
    }
    public void SetAsLeader(bool value) {
        IsLeader = value;
        if (value) {
            IsNextLeader = false;
            _camera.Current = true;
        } else {
            IsNextLeader = false;
            _camera.TurnOff();
        }
    }
    
    protected override void Die() {
        if (!IsAlive) return;
        base.Die();

        EmitSignal(nameof(Died), this);
    }

}

