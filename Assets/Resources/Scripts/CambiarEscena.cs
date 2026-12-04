using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    //Esta es la funcion que hace que vayas a la escena de Gameplay.
    public void IrMenu() 
    {
        SceneManager.LoadScene("Gameplay"); //Esta es la llamada que carga la escena Gameplay

    }

    public void MenuInicio()
    {
        SceneManager.LoadScene("Menú"); //Esta es la llamada que carga la escena Menu

    }
}
