using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

//Класс с логикой кнопок на главном игровом экране
public class MainScreen : MonoBehaviour
{
    public void AppClose()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif

    }

    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
