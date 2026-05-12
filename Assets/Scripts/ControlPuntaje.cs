using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ControlPuntaje : MonoBehaviour
{
    private int puntajeJugador1 = 0;
    private int puntajeJugador2 = 0;

    public GameObject textoPuntaje1;
    public GameObject textoPuntaje2;

    private Text etiquetaPuntaje1;
    private Text etiquetaPuntaje2;

    public int metaParaGanar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
            this.etiquetaPuntaje1 = this.textoPuntaje1.GetComponent<Text>();
            this.etiquetaPuntaje2 = this.textoPuntaje2.GetComponent<Text>();

            ActualizarTextos();
            DetectarGanador();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //private void FixedUpdate()
    //{
    //    Text etiquetaPuntaje1 = this.textoPuntaje1.GetComponent<Text>();
    //    etiquetaPuntaje1.text = this.puntajeJugador1.ToString();

    //    Text etiquetaPuntaje2 = this.textoPuntaje2.GetComponent<Text>();
    //    etiquetaPuntaje2.text = this.puntajeJugador2.ToString();
    //}

    public void GolJugador1()
    {
        this.puntajeJugador1++;
        ActualizarTextos();
        DetectarGanador();
    }

    public void GolJugador2()
    {
        this.puntajeJugador2++;
        ActualizarTextos();
        DetectarGanador();
    }

    private void ActualizarTextos()
    {
        this.etiquetaPuntaje1.text = this.puntajeJugador1.ToString();
        this.etiquetaPuntaje2.text = this.puntajeJugador2.ToString();
    }

    private void DetectarGanador()
    {
        bool ganadorJugador1 = this.puntajeJugador1 >= this.metaParaGanar;
        bool ganadorJugador2 = this.puntajeJugador2 >= this.metaParaGanar;

        if(ganadorJugador1 || ganadorJugador2)
        {
            string mensajeGanador;
            if (ganadorJugador1 && ganadorJugador2) mensajeGanador = "¡Empate!";//no deberia suceder nunca si no se deja el max a 0
            else if (ganadorJugador1) mensajeGanador = "¡Jugador 1 Gana!";
            else mensajeGanador = "¡Jugador 2 Gana!";
            print(mensajeGanador);
            SceneManager.LoadScene("JuegoTerminado");
        }
    }

    
}
