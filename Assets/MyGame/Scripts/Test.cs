using UnityEngine;

public class Test : MonoBehaviour
{
    public string LoadedSceneName;
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            SceneLoader.Instance.GoToScene(LoadedSceneName);
        }
    }
}
