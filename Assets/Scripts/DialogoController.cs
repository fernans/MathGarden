using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows.Speech;


public class DialogoController : MonoBehaviour
{
    public enum dificultades {sumar, restar, multiplicar, dividir }

    PuertaController puerta = null;
    int respuestaCorrecta = 0;

    public TextMeshProUGUI pregunta;
    public TextMeshProUGUI[] respuestas;

    public AudioSource fondoloop;
    public AudioClip inicio;

    KeywordRecognizer dictation;
    int resultado=0;
    
    public void activar(PuertaController puerta, DialogoController.dificultades dificultad)
    {
        this.puerta = puerta;
        gameObject.SetActive(true);

        fondoloop.Play();
        fondoloop.PlayOneShot(inicio);

        //int operacion = Random.Range(0, (int)dificultad+1);
        int operacion = (int)dificultad;
        int num1, num2;
        switch (operacion)
        {
            case 0: // sumar
                resultado = Random.Range(1, 100);
                num1 = Random.Range(1, resultado - 2);
                num2 = resultado - num1;
                pregunta.text = num1 + " + " + num2;
                break;
            case 1: // restar
                resultado = Random.Range(1, 100);
                num1 = Random.Range(1, 100-resultado);
                num2 = resultado + num1;
                pregunta.text = num2 + " - " + num1;
                break;
            case 2: // multiplicar
                do {
                    resultado = Random.Range(1, 100);
                    num1 = Random.Range(2, 11);
                } while (resultado % num1 > 0);                
                num2 = resultado / num1;
                pregunta.text = num1 + " x " + num2;
                break;
            case 3: // dividir
                do
                {
                    num1=Random.Range(1, 100);
                    num2 = Random.Range(2, 11);
                    resultado = num1 / num2;
                } while (num1 % num2 > 0);
                pregunta.text = num1 + " / " + num2;
                break;
            default: break;
        }

        respuestaCorrecta = Random.Range(0, 3);

        foreach (TextMeshProUGUI resp in  respuestas)
        {
            int otro = resultado;
            while (otro==resultado) otro = Random.Range(0, 100);
            resp.text = otro.ToString();
        }
        respuestas[respuestaCorrecta].text = resultado.ToString();

        dictation.Start();
    }

    public void botonResponder(int opcion)
    {
        dictation.Stop();
        puerta.resolver(opcion==respuestaCorrecta);
        gameObject.SetActive(false);

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);
        fondoloop=GetComponent<AudioSource>();

        string[] diccionarioNumeros=new string[101];
        for (int i = 0; i <= 100; i++) diccionarioNumeros[i] = i.ToString();
        dictation = new KeywordRecognizer(diccionarioNumeros);

        dictation.OnPhraseRecognized += Dictation_OnPhraseRecognized;
    }

    private void Dictation_OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        if (gameObject.activeSelf)
        {
            int numero;
            botonResponder((int.TryParse(args.text, out numero) && numero == resultado)?respuestaCorrecta:-1);
        }
    }

    // Update is called once per frame
    void Update()
    {
    }
}
