using UnityEngine;

public class kenn : MonoBehaviour
{
    private Quaternion initialRotation;
    public Transform targetPoint;
    public float swingSpeed = -90f;
    public float swingAngle = -180f; // 振る範囲
    private float currentAngle = 0f;
    private bool isSwinging = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialRotation = transform.rotation;
        currentAngle = 90f; // 開始位置（右後ろなど）
    }

    // Update is called once per frame
    void LateUpdate()
    {
        //if (targetPoint != null)
        //{
        //    // 親子にせず、毎フレーム位置と向きをコピーする
        //    transform.position = targetPoint.position;
        //    transform.rotation = targetPoint.rotation;
        //}

        
        currentAngle -= swingSpeed * Time.deltaTime;

        // 手元の位置を基準に、角度を計算して配置
        Quaternion rotation = targetPoint.rotation * Quaternion.Euler(0, currentAngle/2-20, 0);
        transform.position = targetPoint.position + (rotation * Vector3.forward * 2f); // 1.5fは剣の長さ分外側へ
        transform.rotation = rotation;

        if (currentAngle >= swingAngle / 2)
        {
            isSwinging = false;
            // ここで Destroy(gameObject) してもOK
        }

    }
}
