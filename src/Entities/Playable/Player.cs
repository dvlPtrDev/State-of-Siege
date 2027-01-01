using Godot;

public class Player : Character {
    [Export] private readonly NodePath _cameraPath; 
    [Export] private readonly NodePath _resistanceControllerPath;

    private PlayerCamera _camera;
    private ResistanceController _resistanceController;
    
    [Signal]
    public delegate void Died(Player player);

    public bool IsLeader { get; private set; } = false; 
    [Export] public bool IsNextLeader { get; private set; } = false;
    public override void _Ready() {
        if (!SetNodes()) return;

        IsPlayable = true;
        PlayerInput.CaptureMouse();
        _resistanceController.RegisterPlayer(this);
    }
    public override void _ExitTree() {
        base._ExitTree();
        _resistanceController.UnregisterPlayer(this);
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
        if (!IsAlive || !IsLeader) return;
        if (@event is InputEventMouseMotion motion && PlayerInput.IsMouseCaptured()) {
            _camera.LookAround(motion.Relative);    
        }
        if (Input.IsActionPressed("die")) TakeDamage(100f);    
        
    }
    public void SetAsLeader(bool value) {
        IsLeader = value;
        if (value) {
            IsNextLeader = false;
            _camera.TurnOn();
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
    private bool SetNodes() {
        if (_cameraPath != null && !_cameraPath.IsEmpty() ) 
            _camera = GetNode<PlayerCamera>(_cameraPath);
        if (_resistanceControllerPath != null && !_resistanceControllerPath.IsEmpty())
            _resistanceController = GetNode<ResistanceController>(_resistanceControllerPath);

        if (_camera == null || _resistanceController == null) {
            GD.Print("Camera or resistance controller is null");
            return false;
        }
        return true;
    }
}

