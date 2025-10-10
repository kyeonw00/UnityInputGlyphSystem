using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneButton : MonoBehaviour
{
    [SerializeField] private string sceneNameToLoad;

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneNameToLoad);
    }
}