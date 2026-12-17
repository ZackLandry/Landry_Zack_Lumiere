using UnityEngine;
using UnityEngine.SceneManagement;

public class ChargeurScene : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Charger(string nomScene)
    {
        SceneManager.LoadScene(nomScene);
    }
}
