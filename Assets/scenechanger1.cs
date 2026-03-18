using UnityEngine;
using UnityEngine.SceneManagement; // シーン管理に必要

public class SceneChanger1 : MonoBehaviour
{
    // ボタンから呼び出すための関数
    public void LoadNextScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}

