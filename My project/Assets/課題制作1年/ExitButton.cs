using UnityEngine;

public class ExitButton : MonoBehaviour
{
    // ボタンが押されたら呼ばれる
    public void QuitGame()
    {
        // エディタでは止めるだけ
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // ビルド時はアプリを終了
        Application.Quit();
#endif
    }
}