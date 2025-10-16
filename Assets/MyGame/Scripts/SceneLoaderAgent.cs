using UnityEngine;

public class SceneLoaderAgent : MonoBehaviour
{
    public void LoadScene(string SceneName)
    {
        SceneLoader.Instance.GoToScene(SceneName);
    }
}
