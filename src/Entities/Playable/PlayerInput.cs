
using Godot;

public static class PlayerInput {
    public static void CaptureMouse() => 
        Input.MouseMode = Input.MouseModeEnum.Captured;

    public static bool IsMouseCaptured() =>
        Input.MouseMode == Input.MouseModeEnum.Captured;
    public static Vector3 GetMoveDirection() {
        float x = Input.GetActionStrength("move_right") - Input.GetActionStrength("move_left");
        float z = Input.GetActionStrength("move_forward") - Input.GetActionStrength("move_back");
        return new Vector3(x, 0f, z).Normalized();
    }
    public static bool IsRunning() => Input.IsActionPressed("sprint");
    public static bool IsCrouching() => Input.IsActionPressed("crouch");
    public static bool IsJumping() => Input.IsActionJustPressed("jump");
}