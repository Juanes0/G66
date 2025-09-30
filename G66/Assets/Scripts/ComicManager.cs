using UnityEngine;
using UnityEngine.SceneManagement;

public class ComicManager : MonoBehaviour
{
    public void MostrarFinalBueno()
    {
        SceneManager.LoadScene("FinalBueno");
    }

    public void MostrarFinalMalo()
    {
        SceneManager.LoadScene("FinalMalo");
    }
}
