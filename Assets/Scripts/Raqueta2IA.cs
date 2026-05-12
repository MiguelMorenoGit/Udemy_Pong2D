using UnityEngine;

public class Raqueta2IA : MonoBehaviour
{
    public float velocidadMovimiento;
    public GameObject pelota;

    private Rigidbody2D myRigidBody2D;

    private void Awake()
    {
        this.myRigidBody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if(Mathf.Abs(this.transform.position.y - pelota.transform.position.y) > 50)
        {
            //mover raqueta
            if(transform.position.y < pelota.transform.position.y)
            {
                //mover hacia arriba
                myRigidBody2D.linearVelocity = new Vector2(0, 1) * this.velocidadMovimiento;
            }
            else
            {
                //mover hacia abajo
                myRigidBody2D.linearVelocity = new Vector2(0, -1) * this.velocidadMovimiento;
            }

        } 
        else
        {
            // no mover raqueta
            myRigidBody2D.linearVelocity = Vector2.zero;
        }
    }
}
