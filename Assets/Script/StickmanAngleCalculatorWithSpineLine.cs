using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class StickmanAngleCalculatorWithSpineLine : MonoBehaviour
{
    // 体幹角度計算用のジョイント (中点計算に使用)
    public Transform leftHipJoint; // 左腰
    public Transform rightHipJoint; // 右腰
    public Transform leftShoulderJoint; // 左肩
    public Transform rightShoulderJoint; // 右肩

    // UI表示用 (Unity Editorで割り当てる)
    public TextMeshProUGUI angleTextUI; // TextMeshProUGUIが必要です

    // 体幹軸描画用のLine Renderer
    private LineRenderer spineAxisLine;

    void Start()
    {
        // --- 1. Line Rendererの動的生成 ---
        spineAxisLine = gameObject.AddComponent<LineRenderer>();
        spineAxisLine.positionCount = 2; // 2点（腰中点と肩中点）のみ

        // --- 2. マテリアルの生成と設定 ---
        // Unlit/Colorシェーダーを使用するマテリアルを生成
        Material axisLineMaterial = new Material(Shader.Find("Unlit/Color"));
        spineAxisLine.material = axisLineMaterial;

        // --- 3. ラインの見た目設定 (強調表示) ---
        spineAxisLine.startWidth = 0.1f;
        spineAxisLine.endWidth = 0.4f;
        spineAxisLine.startColor = Color.blue; // 通常時の色
        spineAxisLine.endColor = Color.blue;
    }

    void Update()
    {
        CalculateAndVisualizeSpineAngle();
    }

    // 体幹軸描画は不要になったため削除
    /*
    void DrawLine(LineRenderer lineRenderer, Transform[] joints)
    {
        if (lineRenderer == null || joints == null || joints.Length < 2)
        {
            return;
        }

        lineRenderer.positionCount = joints.Length;
        for (int i = 0; i < joints.Length; i++)
        {
            lineRenderer.SetPosition(i, joints[i].position);
        }
    }
    */

    void CalculateAndVisualizeSpineAngle()
    {
        // ジョイントがすべて割り当てられているかチェック
        if (leftHipJoint == null || rightHipJoint == null ||
            leftShoulderJoint == null || rightShoulderJoint == null)
        {
            if (angleTextUI != null)
            {
                angleTextUI.text = "ジョイント未割り当て";
            }
            spineAxisLine.enabled = false;
            return;
        }
        spineAxisLine.enabled = true;

        // --- 1. 両腰の中点 (Hip Center) を計算 ---
        Vector3 hipPos = (leftHipJoint.position + rightHipJoint.position) / 2f;

        // --- 2. 両肩の中点 (Shoulder Center) を計算 ---
        Vector3 shoulderPos = (leftShoulderJoint.position + rightShoulderJoint.position) / 2f;

        // 3. 体幹ベクトルの定義
        Vector3 torsoVector = shoulderPos - hipPos;

        // 4. 体幹軸ラインの描画 (強調表示)
        spineAxisLine.SetPosition(0, hipPos);
        spineAxisLine.SetPosition(1, shoulderPos);

        // --- 5. 垂直軸 (Y軸) との角度を計算 (3D空間全体で判定) ---
        // Vector3.Angleは、torsoVectorがどの方向に傾いていても、垂直(Vector3.up)からの角度を正確に計算します。
        float angleToVertical = Vector3.Angle(torsoVector, Vector3.up);

        // 角度の表示と色による警告
        if (angleTextUI != null)
        {
            // 体幹が垂直な場合が0度、前傾・側屈するほど角度が増える
            angleTextUI.text = $"体幹角度: {angleToVertical:F1}°";

            if (angleToVertical > 45f) // 45度を超えたら警告
            {
                angleTextUI.color = Color.red;
                spineAxisLine.startColor = Color.red; // ラインの色も警告色に
                spineAxisLine.endColor = Color.red;
            }
            else
            {
                angleTextUI.color = Color.white;
                spineAxisLine.startColor = Color.yellow; // ラインの色を通常色に
                spineAxisLine.endColor = Color.yellow;
            }
        }
    }
}