using UnityEngine;

public class FollowOVRCamera : MonoBehaviour
{
    public Transform cameraTransform; // OVRCameraRig の CenterEyeAnchor を指定
    public Vector3 offset = new Vector3(0, 0, 2); // カメラに対する UI の相対位置

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        // カメラの位置と方向を基準に UI を移動
        transform.position = cameraTransform.position
            + cameraTransform.forward * offset.z
            + cameraTransform.right * offset.x
            + cameraTransform.up * offset.y;

        // UI を常にカメラに向ける
        transform.rotation = Quaternion.LookRotation(transform.position - cameraTransform.position);
    }
}
