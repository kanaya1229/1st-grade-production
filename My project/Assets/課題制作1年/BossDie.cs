using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossDie : MonoBehaviour
{  
    // 監視するボス
    public GameObject boss;

    // 切り替え先のScene名
    public string nextSceneName = "NextScene";

    void Update()
    {
        // Bossが消えたか確認
        if (boss == null)
        {
            // Sceneをロード
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
