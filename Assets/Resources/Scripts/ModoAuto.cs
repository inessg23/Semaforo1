using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
 
    //Bloque de varibables
    public GameObject[] BloquesColores;
    private bool flag;
    private Coroutine miCorrutina;

    //Corrutina
    private IEnumerator FuncionAutomatica()
    {
        CambiarRojo();
        //esperar
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        //esperar
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        //esperar
        yield return new WaitForSeconds(2.5f);

        flag = false;
        IniciarAutomatico();
    }
    //Funcion que inicia la corrutina
    public void IniciarAutomatico()
    {
        //Compruebo si está bajada la barrera
        if (flag == false)
        {
            //Subo la bandera
            flag = true;
            //Llama a la corrutina
            miCorrutina = StartCoroutine(FuncionAutomatica());
        }
    }


    public void DeternerCorrutinas()
    {
        //Detiene todas las corrutinas que estén activas en la escena
        StopAllCoroutines();
    }

    public void DeternerUnaCorrutina()
    {
        if (miCorrutina != null)
        {//Detiene la corrutina que le he especificado, en este caso miCorrutina
            StopCoroutine(miCorrutina);
            //Buena práctica
            flag = false;
            miCorrutina = null;
        }
    }

    public void CambiarRojo()
    {
        //Cojo el índice 0 del array que sé que es el rojo y lo enciendo
        BloquesColores[0].SetActive(true);
        //Cojo los índices 1 y 2, que son el bloque amarillo y verde y los apago
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }

    public void CambiarAmarillo()
    {
        //Cojo el índice 1 del array que sé que es el amarillo y lo enciendo
        BloquesColores[1].SetActive(true);
        //Cojo los índices 0 y 2, que son el bloque rojo y verde y los apago
        BloquesColores[0].SetActive(false);
        BloquesColores[2].SetActive(false);
    }

    public void CambiarVerde()
    {
        //Cojo el índice 2 del array que sé que es el verde y lo enciendo
        BloquesColores[2].SetActive(true);
        //Cojo los índices 0 y 1, que son el bloque rojo y amarillo y los apago
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
    }




}
