using System.Security;
using Godot;

public class Character : KinematicBody {
    protected enum MovementMode {
        Walk, 
        Sprint, 
        Crouch
    }

    private readonly float maxHP = 100;
    protected float HP { get; private set; } = 100;
    
    protected bool IsPlayable; 
    protected bool IsLeader;
    protected bool IsAlive;
    [Export] protected bool IsNextLeader;
    

    
    protected readonly float walkSpeed = 4f;
    protected readonly float crouchSpeed = 2f;
    private readonly float sprintSpeed = 7.5f;

    private readonly float gravity = 9.8f;
    
    private readonly float jumpForce = 8f;
    protected bool WantJump { private get; set; } = false;

    protected Vector3 Velocity = Vector3.Zero; // Vetor de velocidade atual
    // private void Move(Vector3 direction) {

    protected void CalculateHorizontalMovement(Vector3 dir, MovementMode mode) {  
        dir.y = 0;
        if (dir == Vector3.Zero) {
            Velocity.x = 0f;
            Velocity.z = 0f;
            return;
        };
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
        if (WantJump) {
            WantJump = false;
            Velocity.y = jumpForce;
        }
    }

// ------
    protected void TakeDamage(float damage) {
        HP -= damage;
        if (IsDead()) Die();
    }   
    protected bool IsDead() => Mathf.Clamp(HP, 0, maxHP) <= 0;
    protected virtual void Die() {
        if (!IsAlive) return;
        IsAlive = false;
        IsLeader = false;
        IsPlayable = false;
        
        // TODO: desativar colisão, hud, ativar animação, soundtrack
    }
// ------
    private float GetSpeedByMode(MovementMode mode) {
        if (mode == MovementMode.Sprint) return sprintSpeed;
        else if(mode == MovementMode.Crouch) return crouchSpeed;
        else return walkSpeed;
    }

}