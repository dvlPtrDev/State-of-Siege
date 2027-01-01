
using System.ComponentModel;
using Godot;

public class PlayerCamera : Camera {
    [Export] public float MouseSensitivity = 0.0025f;

    [Export] public float MinPitchDegrees = -80f;
    [Export] public float MaxPitchDegrees = 80f;
    private float _pitch; // Inclinação vertical da visão

    public override void _Ready() {
        base._Ready();
    }

    public void LookAround(Vector2 mouseDelta) {
        LookHorizontal(mouseDelta);
        LookVertical(mouseDelta);
    }
    public Vector3 GetCameraRight() {
        return this.GlobalTransform.basis.x;
    }
    public Vector3 GetCameraForward() {
        return -this.GlobalTransform.basis.z;
    }
    public Vector3 GetDirectionFromCamera(Vector3 inputXZ) {

        Vector3 cameraVectorForward = GetCameraForward();
        Vector3 cameraVectorRight = GetCameraRight();
        // --- Pega o ponto onde a câmera está olhando

        cameraVectorForward.y = 0f;
        cameraVectorForward = cameraVectorForward.Normalized();
        cameraVectorForward *= inputXZ.z;

        cameraVectorRight.y = 0;
        cameraVectorRight = cameraVectorRight.Normalized();
        cameraVectorRight *= inputXZ.x;

        Vector3 direction = cameraVectorForward + cameraVectorRight;
        return direction.Normalized();
    }
    public void TurnOff() {
        SetProcess(false);
        SetPhysicsProcess(false);
        ClearCurrent();
    }
    public void TurnOn() {
        SetProcess(true);
        SetPhysicsProcess(true);
        MakeCurrent();
    }
    private void LookVertical(Vector2 mouseDelta) {
        _pitch -= mouseDelta.y * MouseSensitivity; // Movimento do mouse ajusta o pitch

        float minRad = Mathf.Deg2Rad(MinPitchDegrees);
        float maxRad = Mathf.Deg2Rad(MaxPitchDegrees);
        _pitch = Mathf.Clamp(_pitch, minRad, maxRad);
        
        Rotation = new Vector3(_pitch, Rotation.y, Rotation.z); // Cima e baixo
    }
    private void LookHorizontal(Vector2 motion) {
        float yawDelta = -motion.x * MouseSensitivity;
        RotateY(yawDelta); // Esquerda e direita
    }
    
}