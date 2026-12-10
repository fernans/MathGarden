using UnityEngine;

public class PuertaController : MonoBehaviour
{

    public DialogoController.dificultades dificultad;
    public AudioClip acierto, fallo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    ConejoController conejo = null;

    bool puertaActivadaRecientemente=false;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !puertaActivadaRecientemente)
        {
            conejo = collision.gameObject.GetComponent<ConejoController>();
            if (conejo != null)
            {
                conejo.desactivar(ConejoController.estados.calculando);
                DialogoController dialogo = FindFirstObjectByType<DialogoController>(FindObjectsInactive.Include);
                if (dialogo != null)
                {
                    dialogo.activar(this, dificultad);
                    puertaActivadaRecientemente = true;
                }
                foreach (EnemyController enem in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
                {
                    enem.estado = EnemyController.estados.esperando;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) puertaActivadaRecientemente = false;
    }

    public void resolver(bool acertado)
    {
        conejo.reactivar();
        conejo = null;
        foreach (EnemyController enem in FindObjectsByType<EnemyController>(FindObjectsSortMode.None)) { enem.estado=EnemyController.estados.patrullar; }

        GetComponent<AudioSource>().PlayOneShot(acertado ? acierto : fallo);

        if (acertado)
        {
            GetComponent<ParticleSystem>().Emit(20);
            GetComponent<BoxCollider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;
            Invoke("Desaparecer", 1);
        }
    }

    private void Desaparecer()
    {
        gameObject.SetActive(false);
        GetComponent<BoxCollider2D>().enabled = true;
        GetComponent<SpriteRenderer>().enabled = true;
        puertaActivadaRecientemente = false;
    }

}
