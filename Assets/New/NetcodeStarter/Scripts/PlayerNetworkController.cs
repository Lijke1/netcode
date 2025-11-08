using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(NetworkObject))]
public class PlayerNetworkController : NetworkBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float rotationSpeed = 12f;
    public float gravity = -9.81f;
    public float jumpForce = 4f;

    private CharacterController controller;
    private Vector3 velocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            Camera.main.GetComponent<CameraOrbit>().SetTarget(transform);
        }
    }

    private void Update()
    {
        // ✅ TYLKO właściciel może sterować, ale NIE wyłączamy całego skryptu!
        if (!IsOwner) return;

        float hor = Input.GetAxisRaw("Horizontal");
        float ver = Input.GetAxisRaw("Vertical");

        // Jeśli nie ma inputu — zatrzymaj
        if (hor == 0f && ver == 0f)
        {
            ApplyGravity();
            return;
        }

        Transform cam = Camera.main.transform;

        // Kierunek względem kamery (TPS movement)
        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        forward.y = right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = (forward * ver + right * hor).normalized;

        controller.Move(direction * moveSpeed * Time.deltaTime);

        // Obrót postaci w kierunku ruchu
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        ApplyGravity();
    }

    void ApplyGravity()
    {
        if (controller.isGrounded)
        {
            velocity.y = -2f;
            if (Input.GetButtonDown("Jump"))
                velocity.y = jumpForce;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
