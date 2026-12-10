using UnityEngine;

public class EnemyController : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rb;

    public float velocidad;
    Vector2 patrullaVel;
    Transform perseguirTarget = null;

    public enum estados { patrullar, perseguir, esperando }
    public estados estado = estados.patrullar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        patrullaVel = new Vector2( 1, 0);
        if (Random.Range(0, 100) < 50) patrullaVel.x *= -1;

        rb= GetComponent<Rigidbody2D>();
        anim= GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (estado == estados.patrullar)
        {
            rb.linearVelocity = patrullaVel * velocidad*0.8f;
        } else if (estado == estados.perseguir)
        {
            rb.linearVelocity = (perseguirTarget.position - transform.position).normalized * velocidad*1.2f;
        } else if (estado == estados.esperando)
        {
            rb.linearVelocity=Vector2.zero;
        }

        string animat = "EnemigoLeft";
        if (rb.linearVelocity.normalized.x >  0)    animat = "EnemigoRight";
        if (rb.linearVelocity.normalized.x <  0)    animat = "EnemigoLeft";
        if (rb.linearVelocity.normalized.y >  0.5f) animat = "EnemigoUp";
        if (rb.linearVelocity.normalized.y < -0.5f) animat = "EnemigoDown";
        anim.Play(animat);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Escenario"))
        {
            patrullaVel.x *= -1;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            estado = estados.perseguir;
            perseguirTarget = collision.transform;
            GetComponent<AudioSource>().Play();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            estado = estados.patrullar;
            perseguirTarget = null;
        }
    }
}
