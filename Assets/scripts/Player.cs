using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Animations;

public class Player : MonoBehaviour
{
    public static float Velocity { get; set; } = default;
    private InputSystem_Actions controls;
    private readonly float speed = 0.01f;

    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    void OnEnable() => controls.Enable();
    void OnDisable() => controls.Disable();

    void Update()
    {
        Velocity = controls.Player.Move.ReadValue<Vector2>().x * speed;
        transform.position = new Vector3(transform.position.x + Velocity, transform.position.y, transform.position.z);
    }
}
