using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // <-- IMPORTANTE: Añadimos esto para que funcione el SceneManager

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Pantallas")]
    [SerializeField] private GameObject gameOverCanvas;
    [SerializeField] private GameObject victoriaCanvas;

    private int enemigosRestantes;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (gameOverCanvas != null) gameOverCanvas.SetActive(false);
        if (victoriaCanvas != null) victoriaCanvas.SetActive(false);

        enemigosRestantes = GameObject.FindGameObjectsWithTag("Enemy").Length;
        Debug.Log($"Enemigos en escena: {enemigosRestantes}");
    }

    public void EnemigoDerrotado()
    {
        enemigosRestantes--;
        Debug.Log($"Enemigos restantes: {enemigosRestantes}");

        if (enemigosRestantes <= 0)
        {
            MostrarVictoria();
        }
    }

    public void MostrarGameOver()
    {
        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(true);
            Time.timeScale = 0f;

            // --- AQUÍ ACTIVAMOS EL MOUSE ---
            Cursor.lockState = CursorLockMode.None; // Desbloquea el mouse para que se pueda mover por la pantalla
            Cursor.visible = true;                  // Hace que el puntero sea visible de nuevo
        }
    }

    public void MostrarVictoria()
    {
        if (victoriaCanvas != null)
        {
            victoriaCanvas.SetActive(true);
            Time.timeScale = 0f;

            // --- AQUÍ ACTIVAMOS EL MOUSE ---
            Cursor.lockState = CursorLockMode.None; // Desbloquea el mouse
            Cursor.visible = true;                  // Hace visible el mouse
        }
    }

    public void ReintentarNivel()
    {
        Time.timeScale = 1f;

        // Esto detecta automáticamente en qué escena estás (ej. "SampleScene") y la recarga
        string nombreEscenaActual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(nombreEscenaActual);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("inicio"); // Asegúrate de que el nombre coincida exactamente con tu escena de menú
    }
}