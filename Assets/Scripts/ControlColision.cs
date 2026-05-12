using UnityEngine;

public class ControlColision : MonoBehaviour
{
    public MovimientoPelota moverPelota;
    public ControlPuntaje controlPuntaje;

    void ReboteConRaqueta(Collision2D colision)
    {
        Vector3 posicionPelota = this.transform.position;
        Vector3 posicionRaqueta = colision.gameObject.transform.position;
        float alturaColisionRaqueta = colision.collider.bounds.size.y;

        float x;
        if (colision.gameObject.name == "Raqueta1") x = 1;
        else x = -1;

        float y = (posicionPelota.y - posicionRaqueta.y) / alturaColisionRaqueta;

        this.moverPelota.AumentarContadorGolpes();
        this.moverPelota.MoverPelota(new Vector2(x, y));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Raqueta1" || collision.gameObject.name == "Raqueta2")
        {
            this.ReboteConRaqueta(collision);
        }
        else if (collision.gameObject.name == "ParedDerecha")
        {
            //print("Pared Derecha Golpeada");
            this.controlPuntaje.GolJugador1();
            StartCoroutine(this.moverPelota.IniciarPelota(false));

        }
        else if (collision.gameObject.name == "ParedIzquierda")
        {
            //print("Pared Izquierda Golpeada");
            this.controlPuntaje.GolJugador2();
            StartCoroutine(this.moverPelota.IniciarPelota(true));

        }
    }


}
