using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Symphonie.Capybara {
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(CharacterController))]
    public class CapybaraMovement : MonoBehaviour
    {
        public Vector3 DesiredVelocity { get; set; }
        
        Vector3 _AimingDirection;
        public Vector3 AimingDirection { 
            get => _AimingDirection; 
            set {
                if (value.sqrMagnitude > 0.0001f)
                    _AimingDirection = value.normalized;
            }
        }

        [Header("Component References")]
        public Animator Animator;
        public CharacterController CharacterController;

        [Header("Animator Parameters")]
        public string RightMoveSpeedParam = "MoveSpeedX";
        public string ForwardMoveSpeedParam = "MoveSpeedZ";
        public string MoveSpeedMagnitudeParam = "MoveSpeed";
        public string RotateSpeedParam = "RotateSpeed";

        [Header("Movement")]
        [Tooltip("Meters per second")]
        public float MaxSpeed = 1;
        [Range(0, 2)]
        public float SmoothTime = 0.1f;

        [Tooltip("Degrees per second")]
        public float MaxRotateSpeed = 180;

        public float RotateSpeedAccel = 20;
        
        [Range(0, 2)]
        public float RotateSmoothTime = 0.3f;

        [Range(-2, 2)]
        public float RotatingMovementCompensation = 0;

        [Header("Debug")]
        public bool DrawDebugGizmos = false;



        private CharacterController CharCtrl {
            get => CharacterController;
            set => CharacterController = value;
        }




        Vector3 DesiredVelDeri;
        Vector3 SmoothDesiredVel;
        Vector3 AimingDirDeri;
        float DeltaRotAngleDeri;


        private void Awake() {
            if (this.Animator == null) 
                Animator = GetComponentInChildren<Animator>();
            if (this.CharacterController == null)
                CharCtrl = GetComponent<CharacterController>();

            if (this.Animator == null || this.CharacterController == null) {
                Debug.LogError("Animator and Character Controller are needed to work.");
                this.enabled = false;
            }
        }

        private void Start() {
            _AimingDirection = transform.forward;
            DesiredVelocity = Vector3.zero;
        }



        private void Update() {
            // process rotation
            var forwYawPitch = MathUtils.VecToYawPitchMag(transform.forward);
            var aimYawPitch = MathUtils.VecToYawPitchMag(AimingDirection);

            float newDeltaRotAngleDeri = DeltaRotAngleDeri;
            float smoothYaw = Mathf.SmoothDampAngle(forwYawPitch.x, aimYawPitch.x, ref newDeltaRotAngleDeri, RotateSmoothTime, MaxRotateSpeed);
            DeltaRotAngleDeri = Mathf.Clamp(newDeltaRotAngleDeri, DeltaRotAngleDeri - RotateSpeedAccel, DeltaRotAngleDeri + RotateSpeedAccel);

            Animator.SetFloat(RotateSpeedParam, DeltaRotAngleDeri);


            // process translation
            SmoothDesiredVel = Vector3.SmoothDamp(SmoothDesiredVel, DesiredVelocity, ref DesiredVelDeri, SmoothTime);
            float deltaYaw = Mathf.DeltaAngle(forwYawPitch.x, smoothYaw);
            Vector3 compensatedVel = Quaternion.AngleAxis(deltaYaw * RotatingMovementCompensation, Vector3.up) * SmoothDesiredVel;
            var localVel = transform.InverseTransformDirection(compensatedVel);


            Animator.SetFloat(RightMoveSpeedParam, localVel.x);
            Animator.SetFloat(ForwardMoveSpeedParam, localVel.z);
            Animator.SetFloat(MoveSpeedMagnitudeParam, localVel.magnitude);
            

            if (DrawDebugGizmos) {
                Debug.DrawLine(transform.position, transform.position + DesiredVelocity, Color.red);
                Debug.DrawLine(transform.position, transform.position + SmoothDesiredVel, new Color(1, 0.2f, 0));
                Debug.DrawLine(transform.position, transform.position + AimingDirection, Color.blue);
            }
        }


    }





}
