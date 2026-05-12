using UnityEngine;

public class Raqueta1 : MonoBehaviour
{
    public float velocidadMovimiento;

    private void FixedUpdate()
    {
        //Obtenemos el input vertical del jugador (flechas arriba y abajo o W y S)
        float verticalInput = Input.GetAxisRaw("Vertical"); 

        //Asignamos la velocidad al rigidbody multiplicando el input por la velocidad de movimiento
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, verticalInput * velocidadMovimiento); 

    } 
}
