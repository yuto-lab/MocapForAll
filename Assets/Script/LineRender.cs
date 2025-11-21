using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineRender : MonoBehaviour
{
    public Transform[] BodyJoints;
    public Transform[] LeftArmJoints;
    public Transform[] RightArmJoints;
    public Transform[] LeftLegJoints;
    public Transform[] RightLegJoints;


    public LineRenderer BodyLine;
    public LineRenderer LeftArmLine;
    public LineRenderer RightArmLine;
    public LineRenderer LeftLegLine;
    public LineRenderer RightLegLine;

    void Update()
    {
        // ラインを更新
        DrawLine(BodyLine, BodyJoints);
        DrawLine(LeftArmLine, LeftArmJoints);
        DrawLine(RightArmLine, RightArmJoints);
        DrawLine(LeftLegLine, LeftLegJoints);
        DrawLine(RightLegLine, RightLegJoints);
    }
    void DrawLine(LineRenderer lineRenderer, Transform[] joints)
    {
        // nullチェック
        if (lineRenderer == null || joints == null || joints.Length == 0)
        {
            return;
        }

        // Line Rendererの点の数を設定
        lineRenderer.positionCount = joints.Length;

        // 各ジョイントの位置をLine Rendererに設定
        for (int i = 0; i < joints.Length; i++)
        {
            lineRenderer.SetPosition(i, joints[i].position);
        }
    }
}

