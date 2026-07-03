using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float mouseSensitivity = 3f;
    public float minY = -30f;
    public float maxY = 60f;

    private float rotX;
    private float rotY;

    private bool isStopped = false; // ★ 追加

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (isStopped || target == null) return; // ★ ここで停止

        // マウス入力
        rotX += Input.GetAxis("Mouse X") * mouseSensitivity;
        rotY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotY = Mathf.Clamp(rotY, minY, maxY);

        // 回転
        transform.rotation = Quaternion.Euler(rotY, rotX, 0f);

        // プレイヤー追従
        transform.position = target.position + Vector3.up * 1.5f;
    }

    // ★ 外部から止める用
    public void StopCamera()
    {
        isStopped = true;
    }

    public void ResumeCamera()
    {
        isStopped = false;
    }
}