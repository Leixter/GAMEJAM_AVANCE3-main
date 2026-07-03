using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cargar escenas

public class LevelUIController : MonoBehaviour
{
    public void ReintentarNivel()
    {
        // MUY IMPORTANTE: Si pausaste el juego (Time.timeScale = 0) 
        // cuando salió la pantalla de Game Over o Victoria, 
        // debes devolver el tiempo a la normalidad antes de recargar.
        Time.timeScale = 1f;

        // Esto detecta automáticamente en qué escena estás (ej. "SampleScene") y la recarga
        string nombreEscenaActual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(nombreEscenaActual);
    }

    // Te dejo esta función de bonus por si también quieres poner un botón de "Salir al Menú"
    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal"); // Asegúrate que el nombre coincida con tu escena de menú
    }
}