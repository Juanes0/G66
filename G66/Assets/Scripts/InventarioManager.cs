using UnityEngine;
using System.Collections.Generic;

public class InventarioManager : MonoBehaviour
{
    private HashSet<string> objetos = new HashSet<string>();

    public void RecogerObjeto(string nombre)
    {
        objetos.Add(nombre);
        Debug.Log($"Objeto recogido: {nombre}");
    }

    public bool TieneObjeto(string nombre)
    {
        return objetos.Contains(nombre);
    }
}
