using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (FindObjectsByType<ComidaController>(FindObjectsSortMode.None).Length <=0 )
        {
            SceneManager.LoadScene("GANAR");
        }

        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
    }
}
