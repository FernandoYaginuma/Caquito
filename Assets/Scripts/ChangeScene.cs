using UnityEngine.SceneManagement;
using UnityEngine;

public class ChangeScene : MonoBehaviour
{
    public void CarregarCenaFase()
    {
        SceneManager.LoadScene("Fase");
    }

    public void CarregarCenaLogin()
    {
        SceneManager.LoadScene("Login");
    }

    public void CarregarCenaControles()
    {
        SceneManager.LoadScene("Controles");
    }

}
