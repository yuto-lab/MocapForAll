using UnityEngine;

public class BoneTest : MonoBehaviour
{
    public Animator anim;
    Transform rightLowerLeg;

    void Start()
    {
        rightLowerLeg = anim.GetBoneTransform(HumanBodyBones.RightLowerLeg);
    }

    void Update()
    {
        rightLowerLeg.Rotate(new Vector3(0, 0, 1f));
    }
}