using UnityEngine;

public class PlayerIK : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float idleIKWeight = 0f;
    [SerializeField] private float aimIKWeight = 1f;
    [SerializeField] private float ikBlendSpeed = 10f;

    private Transform rightHandTarget;
    private Transform leftHandTarget;
    private float currentIKWeight = 0f;
    private float targetIKWeight;

    private void Update()
    {
        if (Mathf.Abs(currentIKWeight - targetIKWeight) > 0.01f)
            currentIKWeight = Mathf.Lerp(currentIKWeight, targetIKWeight, Time.deltaTime * ikBlendSpeed);
        else
            currentIKWeight = targetIKWeight;
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (animator == null) return;
        if (leftHandTarget == null || rightHandTarget == null) return;

        ApplyHandIK(AvatarIKGoal.LeftHand, currentIKWeight, leftHandTarget);
        ApplyHandIK(AvatarIKGoal.RightHand, currentIKWeight, rightHandTarget);
    }

    private void ApplyHandIK(AvatarIKGoal hand, float ikWeight, Transform target)
    {
        animator.SetIKPositionWeight(hand, ikWeight);
        animator.SetIKRotationWeight(hand, ikWeight);

        animator.SetIKPosition(hand, target.position);
        animator.SetIKRotation(hand, target.rotation);
    }

    public void SetRightHandTarget(Transform target)
    {
        rightHandTarget = target;
    }

    public void SetLeftHandTarget(Transform target)
    {
        leftHandTarget = target;
    }

    public void SetTargetIKWeightForIdle()
    {
        targetIKWeight = idleIKWeight;
    }

    public void SetTargetIKWeightForAim()
    {
        targetIKWeight = aimIKWeight;
    }
}
