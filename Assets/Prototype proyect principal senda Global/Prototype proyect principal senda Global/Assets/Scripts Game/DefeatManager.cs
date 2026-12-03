using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DefeatManager : MonoBehaviour
{
    [Header("Botones")]
    public Button botonReintentar;
    public Button botonMenu;

    [Header("Nombres de Escenas")]
    public string nombreEscenaNivel = "Level1";
    public string nombreEscenaMenu = "Menu";

    private bool cargandoEscena = false;

    void Awake()
    {
        LiberarCursor();
    }

    void Start()
    {
        Time.timeScale = 1f;
        LiberarCursor();

        if (botonReintentar != null)
        {
            botonReintentar.onClick.RemoveAllListeners();
            botonReintentar.onClick.AddListener(ReiniciarNivel);
        }

        if (botonMenu != null)
        {
            botonMenu.onClick.RemoveAllListeners();
            botonMenu.onClick.AddListener(IrAlMenu);
        }
    }

    void Update()
    {
        // Refuerzo por si algún script de cámara/jugador intenta bloquearlo en el primer frame
        if (!cargandoEscena && (Cursor.lockState != CursorLockMode.None || !Cursor.visible))
        {
            LiberarCursor();
        }
    }

    public void ReiniciarNivel()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;

        Time.timeScale = 1f;
        LiberarCursor();
        DesactivarBotones();

        if (!string.IsNullOrEmpty(nombreEscenaNivel))
        {
            SceneManager.LoadScene(nombreEscenaNivel);
        }
    }

    public void IrAlMenu()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;

        Time.timeScale = 1f;
        LiberarCursor();
        DesactivarBotones();

        if (!string.IsNullOrEmpty(nombreEscenaMenu))
        {
            SceneManager.LoadScene(nombreEscenaMenu);
        }
    }

    void LiberarCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void DesactivarBotones()
    {
        if (botonReintentar != null) botonReintentar.interactable = false;
        if (botonMenu != null) botonMenu.interactable = false;
    }
}