using UnityEngine;

public class HomeMenu : MonoBehaviour
{
    public void OnBeoBeoClick()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("ASMGAM105");
    }
    public void OnSuMitClick()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Lab7");
    }
        public void OnMitBeoClick()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Lab5Menu");
    }
}
