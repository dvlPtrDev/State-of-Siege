using Godot;

public class Character : KinematicBody {
    protected enum MovementMode {
        Walk, 
        Sprint, 
        Crouch
    }

    private readonly float maxHP = 100;
    private float _hp = 100f;
    protected float HP { 
        get => _hp; 
        private set => _hp = Mathf.Clamp(value, 0f, maxHP); 
    }
    
    public bool IsPlayable { get; protected set; } = false; 
    public bool IsAlive { get; protected set; } = true;
    

    
    protected readonly float walkSpeed = 4f;
    protected readonly float crouchSpeed = 2f;
    private readonly float sprintSpeed = 7.5f;

    private readonly float gravity = 9.8f;
    
    private readonly float jumpForce = 8f;
    protected bool WantJump { private get; set; } = false;

    protected Vector3 Velocity = Vector3.Zero; // Vetor de velocidade atual
    protected void CalculateHorizontalMovement(Vector3 dir, MovementMode mode) {  
        dir.y = 0;
        if (dir == Vector3.Zero) {
            Velocity.x = 0f;
            Velocity.z = 0f;
            return;
        }
        float speed = GetSpeedByMode(mode);
        

        Vector3 direction = dir.Normalized();     
        
        Velocity.x = direction.x * speed;
        Velocity.z = direction.z * speed;
        
    }
    
    
    protected void CalculateVerticalMovement(float delta) {
        if (!IsOnFloor()) {
            WantJump = false;
            Velocity.y -= gravity * delta;
            return;
        }
        Velocity.y = 0;
        if (WantJump) {
            WantJump = false;
            Velocity.y = jumpForce;
        }
    }

    protected void TakeDamage(float damage) {
        HP -= damage;
        if (IsDead()) Die();
    }   
    protected virtual void Die() {
        if (!IsAlive) return;
        IsAlive = false;
        GD.Print("Murreu");
        IsPlayable = false;
        // TODO: desativar colisão, hud, ativar animação, soundtrack
    }

    private bool IsDead() => HP <= 0;

    private float GetSpeedByMode(MovementMode mode) {
        if (mode == MovementMode.Sprint) return sprintSpeed;
        else if(mode == MovementMode.Crouch) return crouchSpeed;
        else return walkSpeed;
    }

}