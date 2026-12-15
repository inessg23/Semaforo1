using UnityEngine;

public class AbrirPaneles : MonoBehaviour
{
    //Bloque de variables
   public bool estaEncendido = false; //significa asignación
    public GameObject panelOpciones;
    public GameObject botonInicio;
    public GameObject botonManual;
    public bool botonEncendido;
    public bool botonAutoEncendido;
    public bool botonesManual;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Me aseguro de que las variables empiecen en el estado en el que deberían, cuando empiece el menú no estará desplegado
        estaEncendido = false;
        panelOpciones.SetActive(false);
        botonInicio.SetActive(false);
        botonManual.SetActive(false);

    }

    public void AbrirPanelOpciones()
    {
        if (estaEncendido == false) //== significa comparación.
        {
            //Cambio el valor del booleano a true
            estaEncendido = true;
            //Tiro mensaje de he abierto el panel
            Debug.Log("He abierto el panel");
            //Encender panel
            panelOpciones.SetActive(true);
        }
        else //Aquí entra cuando no se cumple la condición de if
        {
            //Cambio el valor del booleano a false
            estaEncendido = false;
            Debug.Log("He cerrado el panel");
            //Apagar panel
            panelOpciones.SetActive(false);
        }
    }

  

    public void AbrirBotonInicio()
    {
        if (botonAutoEncendido == false) //== significa comparación.
        {
            //Cambio el valor del booleano a true
            botonAutoEncendido = true;
            botonesManual = false;
            //Tiro mensaje de he abierto el panel
            Debug.Log("He abierto el boton");
            //Encender panel
            botonInicio.SetActive(true);
            
        }
        else //Aquí entra cuando no se cumple la condición de if
        {
            //Cambio el valor del booleano a false
            botonAutoEncendido = false;
            Debug.Log("He cerrado el boton");
            //Apagar panel
            botonInicio.SetActive(false);
        }
    }

    public void AbrirBotonManual()
    {
        if (botonEncendido == false) //== significa comparación.
            
        {
            //Cambio el valor del booleano a true
            botonEncendido = true;
            //Tiro mensaje de he abierto el panel
            Debug.Log("He abierto el boton");
            //Encender panel
            botonManual.SetActive(true);
        }
        else //Aquí entra cuando no se cumple la condición de if
        {
            //Cambio el valor del booleano a false
            botonEncendido = false;
            Debug.Log("He cerrado el boton");
            //Apagar panel
            botonManual.SetActive(false);
        }
    }
}


