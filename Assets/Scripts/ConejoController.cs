using UnityEngine;
using UnityEngine.InputSystem;

public class ConejoController : MonoBehaviour
{
    public enum estados {
            vivo,
            muerto,
            calculando
    }

    public estados estado = estados.vivo;

    Rigidbody2D rb;
    Animator anim;
    CircleCollider2D col;
    AudioSource audiosource;

    public float velocidad;
    public InputAction mover;

    public Transform startingPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        anim=GetComponent<Animator>();
        col=GetComponent<CircleCollider2D>();
        audiosource = GetComponent<AudioSource>();

        mover.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        switch (estado)
        {
            case estados.vivo:
                UpdateVivo();
                break;
            case estados.muerto:
                UpdateMuerto();
                break;
            case estados.calculando:
                UpdateCalculando();
                break;
            default:
                break;
        }
    }

    enum direccion
    {
        arriba, abajo, izquierda, derecha
    }
    direccion mirando = direccion.arriba;

    void UpdateVivo()
    {
        Vector2 moverEstado = mover.ReadValue<Vector2>();

        if (moverEstado.y > 0) mirando=direccion.arriba;
        if (moverEstado.y < 0) mirando = direccion.abajo;
        if (moverEstado.x > 0) mirando = direccion.derecha;
        if (moverEstado.x < 0) mirando = direccion.izquierda;

        if (moverEstado.sqrMagnitude > 0)
        {
            if (mirando == direccion.arriba) anim.Play("ConejoUp");
            if (mirando == direccion.abajo) anim.Play("ConejoDown");
            if (mirando == direccion.derecha) anim.Play("ConejoRight");
            if (mirando == direccion.izquierda) anim.Play("ConejoLeft");
        } else
        {
            if (mirando == direccion.arriba) anim.Play("ConejoUpIdle");
            if (mirando == direccion.abajo) anim.Play("ConejoDownIdle");
            if (mirando == direccion.derecha) anim.Play("ConejoRightIdle");
            if (mirando == direccion.izquierda) anim.Play("ConejoLeftIdle");
        }

        rb.linearVelocity = moverEstado.normalized * velocidad;
    }

    void UpdateMuerto()
    {
        Vector2 volando = (startingPoint.position - transform.position);
        if (volando.sqrMagnitude > 0.1f)
        {
            rb.linearVelocity=volando.normalized * velocidad * 3;
            transform.Rotate(0, 0, 360*velocidad * Time.deltaTime);
        } else
        {
            PuertaController[] puertas = FindObjectsByType<PuertaController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var puerta in puertas)
            {
                puerta.gameObject.SetActive(true);
            }

            reactivar();
        }
    }

    void UpdateCalculando()
    {
        col.enabled = false; anim.enabled = false; rb.linearVelocity = Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            desactivar(estados.muerto);
            audiosource.Play();
        }
    }

    public void desactivar(estados nuevoEstado)
    {
        estado = nuevoEstado;
        col.enabled = false;
        anim.enabled = false;
    }

    public void reactivar()
    {
        estado = estados.vivo;
        col.enabled = true;
        anim.enabled = true;
        transform.rotation = Quaternion.identity;
    }

}
