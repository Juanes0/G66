using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    [SerializeField] private float velocidadMovimiento;
    [SerializeField] private float velocidadRotacion;
    [SerializeField] private float velocidadSalto;
    [SerializeField] private float multiplicadorVelocidadLenta = 0.5f;
    [SerializeField] private float multiplicadorVelocidadRapida = 2.0f;

    [SerializeField] private CharacterController characterController;
    [SerializeField] private Transform transformPersonaje;
    [SerializeField] private Camera camaraPersonaje;

    private Vector3 movimiento;
    private float rotacionX;
    private Vector3 velocidadVertical;
    private bool estaEnSuelo;

    private void Update()
    {
        MovimientoDelJugador();
        MovimientoDeCamara();
        AplicarGravedad();
    }

    void MovimientoDelJugador()
    {
        float movX = Input.GetAxis("Horizontal");
        float movZ = Input.GetAxis("Vertical");


        float multiplicadorVelocidad = 1f;
        
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))  //Si se presiona LeftShift la velocidad del personaje sera mas lenta
        {
            multiplicadorVelocidad = multiplicadorVelocidadLenta;
        }
        else if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))  //Si se presiona LeftControl la velocidad del personaje sera mas rapida
        {
            multiplicadorVelocidad = multiplicadorVelocidadRapida;
        }

        movimiento = transform.right * movX + transform.forward * movZ;
        characterController.SimpleMove(movimiento * velocidadMovimiento * multiplicadorVelocidad);

        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && estaEnSuelo)
        {
            velocidadVertical.y = velocidadSalto;
        }
    }

    void MovimientoDeCamara()
    {
        float ratonX = Input.GetAxis("Mouse X") * velocidadRotacion;
        float ratonY = Input.GetAxis("Mouse Y") * velocidadRotacion;

        rotacionX -= ratonY;  
        rotacionX = Mathf.Clamp(rotacionX, -90f, 90f);  //Limite del raton (Maximo -90grados/ 90 grados

        camaraPersonaje.transform.localRotation = Quaternion.Euler(rotacionX, 0, 0);  //Aplicar rotacion a la camara para que se mueva junto al personaje
        transformPersonaje.Rotate(Vector3.up * ratonX);
    }

    void AplicarGravedad()
    {
        // Verificar si está en el suelo
        estaEnSuelo = characterController.isGrounded;
        
        if (estaEnSuelo && velocidadVertical.y < 0)
        {
            velocidadVertical.y = -2f; // Pequeña fuerza hacia abajo para mantener contacto con el suelo
        }

        // Aplicar gravedad
        velocidadVertical.y += Physics.gravity.y * Time.deltaTime;
        
        // Aplicar movimiento vertical
        characterController.Move(velocidadVertical * Time.deltaTime);
    }
}