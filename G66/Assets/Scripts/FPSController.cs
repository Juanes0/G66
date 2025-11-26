using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPSController : MonoBehaviour
{
    CharacterController characterController;

    [Header("Opciones de personaje")]
    public float walkSpeed = 6.0f;
    public float runSpeed = 10.0f;
    public float jumpSpeed = 8.0f;
    public float gravity = 20.0f;

    [Header("Opciones de camara")]
    public Camera cam;
    public float mouseHorizontal = 3.0f;
    public float mouseVertical = 2.0f;
    public float minRotation = -65.0f;
    public float maxRotation = 60.0f;

    float h_mouse, v_mouse;

    [Header("Audio del jugador (FMOD)")]
    public PlayerAudioController audioController;

    private Vector3 move = Vector3.zero;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // [Variables temporales para el audio]
        // Las declaramos fuera para usarlas al final, independientemente del salto
        bool audioIsMoving = false;
        bool audioIsRunning = false;

        // -------------------------
        // Movimiento cámara
        // -------------------------
        h_mouse = mouseHorizontal * Input.GetAxis("Mouse X");
        v_mouse += mouseVertical * Input.GetAxis("Mouse Y");
        v_mouse = Mathf.Clamp(v_mouse, minRotation, maxRotation);

        cam.transform.localEulerAngles = new Vector3(-v_mouse, 0, 0);
        transform.Rotate(0, h_mouse, 0);

        // -------------------------
        // Movimiento personaje
        // -------------------------
        if (characterController.isGrounded)
        {
            move = new Vector3(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical"));

            // Capturamos el estado para el audio
            audioIsMoving = new Vector3(move.x, 0, move.z).magnitude > 0.1f;
            
            if (Input.GetKey(KeyCode.LeftShift) && audioIsMoving)
            {
                move = transform.TransformDirection(move) * runSpeed;
                audioIsRunning = true; // Estado correr
            }
            else
            {
                move = transform.TransformDirection(move) * walkSpeed;
                // audioIsRunning se queda en false (caminar)
            }

            if (Input.GetKey(KeyCode.Space))
                move.y = jumpSpeed;
        }
        
        // Aplicar gravedad
        move.y -= gravity * Time.deltaTime;

        // Mover al jugador
        characterController.Move(move * Time.deltaTime);

        // ------------------------------------------------------------
        // ACTUALIZAR AUDIO FMOD (¡Ahora está fuera del if isGrounded!)
        // ------------------------------------------------------------
        // Nota: Si el personaje está en el aire (saltando), audioIsMoving será false 
        // en este frame porque el input se lee dentro del isGrounded.
        // Si quieres que suene jadeo en el aire, deberíamos mantener el último estado,
        // pero por ahora, al saltar, la respiración bajará a reposo suavemente gracias al Lerp.
        
        if (audioController != null)
        {
            audioController.UpdateMovement(audioIsMoving, audioIsRunning);
        }
    }
}
