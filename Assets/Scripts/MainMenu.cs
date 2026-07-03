using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Asegúrate de que el nombre entre comillas sea EXACTAMENTE el de la escena de tu nivel
    public string nombreNivelJuego = "Nivel1"; 

    public void Jugar()
    {
        Debug.Log("Cargando el juego...");
        // Carga la escena del juego
        SceneManager.LoadScene(nombreNivelJuego);
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        
        // Cierra la aplicación
        Application.Quit();
    }

}