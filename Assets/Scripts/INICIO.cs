using UnityEngine;
using UnityEngine.SceneManagement;

public class INICIO : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Play()
    {
        SceneManager.LoadScene("JUGAR");
    }

    public void AInicio()
    {
        SceneManager.LoadScene("INICIO");
    }

    public void Salir()
    {
        Application.Quit();
    }
}
