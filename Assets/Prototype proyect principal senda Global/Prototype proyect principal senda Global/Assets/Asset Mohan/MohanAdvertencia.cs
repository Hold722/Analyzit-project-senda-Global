using UnityEngine;

public class MohanAdvertencia : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject imagenAdvertencia;    // La imagen (o su Canvas) de advertencia
    public AudioSource audioAdvertencia;    // Si está vacío usa el AudioSource de este objeto

    [Header("Comportamiento")]
    public float cooldownSonido = 5f;       // Tiempo mínimo entre un sonido y otro

    private bool visible;
    private float proximoSonido;

    private void Awake()
    {
        if (audioAdvertencia == null)
            audioAdvertencia = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (imagenAdvertencia != null)
            imagenAdvertencia.SetActive(false);
    }

    // Llamar cuando Mohan detecta al jugador
    public void MostrarAdvertencia()
    {
        if (visible) return;
        visible = true;

        if (imagenAdvertencia != null)
            imagenAdvertencia.SetActive(true);

        if (audioAdvertencia != null && Time.time >= proximoSonido)
        {
            audioAdvertencia.Play();
            proximoSonido = Time.time + cooldownSonido;
        }
    }

    // Llamar cuando Mohan pierde al jugador
    public void OcultarAdvertencia()
    {
        if (!visible) return;
        visible = false;

        if (imagenAdvertencia != null)
            imagenAdvertencia.SetActive(false);
    }
}