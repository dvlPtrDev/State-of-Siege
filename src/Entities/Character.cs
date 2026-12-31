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
    

    
    protected readonly float walkSpeed = 4f;
    protected readonly float crouchSpeed = 2f;
    private readonly float sprintSpeed = 7.5f;

    private readonly float gravity = 9.8f;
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
    private float GetSpeedByMode(MovementMode mode) {
        if (mode == MovementMode.Sprint) return sprintSpeed;
        else if(mode == MovementMode.Crouch) return crouchSpeed;
        else return walkSpeed;
    }
    
}