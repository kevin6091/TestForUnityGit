using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class IKController : MonoBehaviour
{
    Animator _animator = null;
    Stacker _stacker = null;

    public Transform LeftHandTarget { get; set; } = null;
    public Transform RightHandTarget { get; set; } = null;

    public float Weight { get; set; } = 0f;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        if (_animator == null)
        {
            Debug.Log("Animator is null : IKController");
        }
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (_animator == null)
            return;

        if (LeftHandTarget != null)
        {
            _animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, Weight);
            _animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, Weight);

            _animator.SetIKPosition(AvatarIKGoal.LeftHand, LeftHandTarget.position);
            _animator.SetIKRotation(AvatarIKGoal.LeftHand, LeftHandTarget.rotation);
        }

        if(RightHandTarget != null)
        {
            _animator.SetIKPositionWeight(AvatarIKGoal.RightHand, Weight);
            _animator.SetIKRotationWeight(AvatarIKGoal.RightHand, Weight);

            _animator.SetIKPosition(AvatarIKGoal.RightHand, RightHandTarget.position);
            _animator.SetIKRotation(AvatarIKGoal.RightHand, RightHandTarget.rotation);
        }
    }

    public void LinkStackerSocket(Stacker stacker)
    {
        LeftHandTarget = stacker.LeftHandSocket;
        RightHandTarget = stacker.RightHandSocket;
    }
}
