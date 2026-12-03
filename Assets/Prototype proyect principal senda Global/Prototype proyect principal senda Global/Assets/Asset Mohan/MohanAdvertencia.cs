using UnityEngine;

public class MohanAdvertencia : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject imagenAdvertencia;    // La imagen (o su Canvas) de advertencia
    public AudioSource audioAdvertencia;    // Si está vacío lo busca en este objeto o en sus hijos
    public AudioClip sonidoAdvertencia;     // Opcional: si está vacío usa el clip del AudioSource

    [Header("Comportamiento")]
    public float cooldownSonido = 5f;

    private bool visible;
    private float proximoSonido;

    private void Awake()
    {
        if (audioAdvertencia == null)
            audioAdvertencia = GetComponentInChildren<AudioSource>();

        if (audioAdvertencia == null)
            Debug.LogWarning("MohanAdvertencia: no encontré ningún AudioSource. Arrástralo al campo Audio Advertencia.", this);
    }

    private void Start()
    {
        if (imagenAdvertencia != null)
            imagenAdvertencia.SetActive(false);
    }

    public void MostrarAdvertencia()
    {
        if (visible) return;
        visible = true;

        Debug.Log("MohanAdvertencia: advertencia activada");

        if (imagenAdvertencia != null)
            imagenAdvertencia.SetActive(true);

        ReproducirSonido();
    }

    public void OcultarAdvertencia()
    {
        if (!visible) return;
        visible = false;

        if (imagenAdvertencia != null)
            imagenAdvertencia.SetActive(false);
    }

    private void ReproducirSonido()
    {
        if (audioAdvertencia == null || Time.time < proximoSonido) return;

        AudioClip clip = sonidoAdvertencia != null ? sonidoAdvertencia : audioAdvertencia.clip;

        if (clip == null)
        {
            Debug.LogWarning("MohanAdvertencia: el AudioSource no tiene clip asignado.", this);
            return;
        }

        audioAdvertencia.PlayOneShot(clip);
        proximoSonido = Time.time + cooldownSonido;
    }
}