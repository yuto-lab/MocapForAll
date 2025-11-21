using UnityEngine;

public class ModelTracker : MonoBehaviour
{
    // モーキャプのキューブ
    public Transform hipTarget;
    public Transform headTarget; 
    public Transform neckTarget;
    public Transform chestTarget;
    public Transform upperarmRTarget;
    public Transform upperarmLTarget;
    public Transform forearmRTarget;
    public Transform forearmLTarget;
    public Transform handRTarget;
    public Transform handLTarget;
    public Transform thighRTarget;
    public Transform thighLTarget;
    public Transform shinRTarget;
    public Transform shinLTarget;
    public Transform footRTarget;
    public Transform footLTarget;
    public Transform spineTarget;

    // モデルのルート
    public Transform hipRoot;
    public Transform headRoot;  
    public Transform neckRoot;
    public Transform chestRoot;
    public Transform upperarmRRoot;
    public Transform upperarmLRoot;
    public Transform forearmRRoot;
    public Transform forearmLRoot;
    public Transform handRRoot;
    public Transform handLRoot;
    public Transform thighRRoot;
    public Transform thighLRoot;
    public Transform shinRRoot;
    public Transform shinLRoot;
    public Transform footRRoot;
    public Transform footLRoot;
    public Transform spineRoot;

    // 回転オフセット
    public Vector3 hipRotationOffsetEuler;
    public Vector3 headRotationOffsetEuler;
    public Vector3 neckRotationOffsetEuler;
    public Vector3 chestRotationOffsetEuler;
    public Vector3 upperarmRRotationOffsetEuler;
    public Vector3 upperarmLRotationOffsetEuler;
    public Vector3 forearmRRotationOffsetEuler;
    public Vector3 forearmLRotationOffsetEuler;
    public Vector3 handRRotationOffsetEuler;
    public Vector3 handLRotationOffsetEuler;
    public Vector3 thighRRotationOffsetEuler;
    public Vector3 thighLRotationOffsetEuler;
    public Vector3 shinRRotationOffsetEuler;
    public Vector3 shinLRotationOffsetEuler;
    public Vector3 footRRotationOffsetEuler;
    public Vector3 footLRotationOffsetEuler;
    public Vector3 spineRotationOffsetEuler;

    //位置オフセット
    public Vector3 spinePositionOffset; 



    //モデルのボーン
    private Transform hipBone;
    private Transform headBone; 
    private Transform neckBone;
    private Transform chestBone;
    private Transform upperarmRBone;
    private Transform upperarmLBone;
    private Transform forearmRBone;
    private Transform forearmLBone;
    private Transform handRBone;
    private Transform handLBone;
    private Transform thighRBone;
    private Transform thighLBone;
    private Transform shinRBone;
    private Transform shinLBone;
    private Transform footRBone;
    private Transform footLBone;
    private Transform spineBone;


    void Start()
    {
        // "Cube" という名前の子Transformを再帰的に検索
        hipBone = FindChildByName(hipRoot, "B-hips");
        spineBone = FindChildByName(spineRoot, "B-spine");

        headBone = FindChildByName(headRoot, "B-head");
        neckBone = FindChildByName(neckRoot, "B-neck");
        chestBone = FindChildByName(chestRoot, "B-chest");
        upperarmRBone = FindChildByName(upperarmRRoot, "B-upperArm.R");
        upperarmLBone = FindChildByName(upperarmLRoot, "B-upperArm.L");
        forearmRBone = FindChildByName(forearmRRoot, "B-forearm.R");
        forearmLBone = FindChildByName(forearmLRoot, "B-forearm.L");
        handRBone = FindChildByName(handRRoot, "B-hand.R");
        handLBone = FindChildByName(handLRoot, "B-hand.L");

        thighRBone = FindChildByName(thighRRoot, "B-thigh.R");
        thighLBone = FindChildByName(thighLRoot, "B-thigh.L");
        shinRBone = FindChildByName(shinRRoot, "B-shin.R");
        shinLBone = FindChildByName(shinLRoot, "B-shin.L");
        footRBone = FindChildByName(footRRoot, "B-foot.R");
        footLBone = FindChildByName(footLRoot, "B-foot.L");
        


        //if (headBone == null) Debug.LogError("頭ボーンが見つかりません");
        //if (neckBone == null) Debug.LogError("首ボーンが見つかりません");
        //if (chestBone == null) Debug.LogError("胸ボーンが見つかりません");
        //if (upperarmRBone == null) Debug.LogError("右肩ボーンが見つかりません");
        // if (upperarmLBone == null) Debug.LogError("左肩ボーンが見つかりません");
    }

    void LateUpdate()
    {
        if (spineBone != null && spineTarget != null)
        {
            spineBone.position = spineTarget.position + spinePositionOffset;
            spineBone.rotation = spineTarget.rotation * Quaternion.Euler(spineRotationOffsetEuler);
        }

        ApplyTransform(headBone, headTarget, Quaternion.Euler(headRotationOffsetEuler));
        ApplyTransform(neckBone, neckTarget, Quaternion.Euler(neckRotationOffsetEuler));
        ApplyTransform(chestBone, chestTarget, Quaternion.Euler(chestRotationOffsetEuler));
        ApplyTransform(upperarmRBone, upperarmRTarget, Quaternion.Euler(upperarmRRotationOffsetEuler));
        ApplyTransform(upperarmLBone, upperarmLTarget, Quaternion.Euler(upperarmLRotationOffsetEuler));
        ApplyTransform(forearmRBone, forearmRTarget, Quaternion.Euler(forearmRRotationOffsetEuler));
        ApplyTransform(forearmLBone, forearmLTarget, Quaternion.Euler(forearmLRotationOffsetEuler));
        ApplyTransform(handRBone, handRTarget, Quaternion.Euler(handRRotationOffsetEuler));
        ApplyTransform(handLBone, handLTarget, Quaternion.Euler(handLRotationOffsetEuler));
        ApplyTransform(thighRBone, thighRTarget, Quaternion.Euler(thighRRotationOffsetEuler));
        ApplyTransform(thighLBone, thighLTarget, Quaternion.Euler(thighLRotationOffsetEuler));
        ApplyTransform(shinRBone, shinRTarget, Quaternion.Euler(shinRRotationOffsetEuler));
        ApplyTransform(shinLBone, shinLTarget, Quaternion.Euler(shinLRotationOffsetEuler));
        ApplyTransform(footRBone, footRTarget, Quaternion.Euler(footRRotationOffsetEuler));
        ApplyTransform(footLBone, footLTarget, Quaternion.Euler(footLRotationOffsetEuler));
        ApplyTransform(hipBone, hipTarget, Quaternion.Euler(hipRotationOffsetEuler));
    }


    private void ApplyTransform(Transform bone, Transform target, Quaternion rotationOffset)
    {
        if (bone != null && target != null)
        {
            bone.position = target.position;
            bone.rotation = target.rotation * rotationOffset;
        }
    }

    // 名前で子Transformを再帰的に検索
    private Transform FindChildByName(Transform parent, string name)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>())
        {
            if (child.name == name)
                return child;
        }
        return null;
    }
}
