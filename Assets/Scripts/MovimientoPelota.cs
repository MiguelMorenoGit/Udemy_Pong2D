using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoPelota : MonoBehaviour
{

    public float velocidadMovimiento;
    public float velocidadExtraPorGolpe;
    public float velocidadMaxima;

    int contadorGolpes = 0;

    private Rigidbody2D rigidBody2D;

    void Awake()
    {
        this.rigidBody2D = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(this.IniciarPelota());
    }

    public IEnumerator IniciarPelota(bool comienzaJugador1 = true)
    {
        this.PosicionarPelota(comienzaJugador1);
        this.contadorGolpes = 0;


        yield return new WaitForSeconds(2);

        if (comienzaJugador1) this.MoverPelota(new Vector2(-1, 0));
        else this.MoverPelota(new Vector2(1, 0));
    }

    void PosicionarPelota(bool comienzaJugador1)
    {
        this.rigidBody2D.linearVelocity = Vector2.zero; //Detenemos la pelota
        if (comienzaJugador1)
        {
            this.gameObject.transform.localPosition = new Vector3(-100, 0, 0);
        }
        else
        {
            this.gameObject.transform.localPosition = new Vector3(100, 0, 0);
        }

    }

    public void MoverPelota(Vector2 dir)
    {
        dir = dir.normalized;

        float velocidad = this.velocidadMovimiento + (this.contadorGolpes * this.velocidadExtraPorGolpe);
        if(velocidad > this.velocidadMaxima) velocidad = this.velocidadMaxima;


        this.rigidBody2D.linearVelocity = dir * velocidad; //Asignamos la velocidad al rigidbody multiplicando la direccion por la velocidad

        print(this.contadorGolpes);
        print(velocidad);
    }

    public void AumentarContadorGolpes()
    {
        float velocidadActual = this.velocidadMovimiento + (this.contadorGolpes * this.velocidadExtraPorGolpe);

        if (velocidadActual < this.velocidadMaxima) this.contadorGolpes++;
    
    }

    
}
