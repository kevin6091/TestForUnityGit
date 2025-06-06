using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Symphonie.Capybara {
    public class SimpleQuadrupedSloper : MonoBehaviour
    {
        [Header("Ground")]
        public LayerMask GroundLayer = -1;
        public float GroundToleranceDist = 0.3f;
        public float AdaptationTime = 0.2f;

        [Header("Bones")]
        public Transform LeftUpperArm;
        public Transform RightUpperArm;

        public Transform LeftThigh;
        public Transform RightThigh;

        public Transform Pelvis;
        public Transform Chest;


        class Bone {
            public Transform Transform;

            public Vector3 RawLocalPosition;
            public Vector3 RawWorldPosition;
            public Quaternion RawWorldRotation;
        }
        

        Transform[] Spines;

        Bone[] AllBones;
        Bone[] LimbRoots;
        Bone[] LimbEnds;

        Bone LeftUpperArmBone;
        Bone RightUpperArmBone;
        Bone LeftThighBone;
        Bone RightThighBone;
        Bone PelvisBone;
        Bone[] SpinesBone;
        Bone ChestBone;

        Vector3 CurrentDeltaRotation;
        Vector3 CurrentDeltaRotDeri;
        Vector3 CurrentDeltaPos;
        Vector3 CurrentDeltaPosDeri;



        private void Reset() {
            this.GroundLayer = LayerMask.GetMask("Default");
        }


        void Assert(bool condition, string message) {
            if (!condition) {
                this.enabled = false;
                throw new System.Exception(message);
            }
        }

        void AssertHierarchy() {
            Assert(LeftUpperArm != null, "LeftUpperArm is null");
            Assert(RightUpperArm != null, "RightUpperArm is null");
            Assert(LeftThigh != null, "LeftThigh is null");
            Assert(RightThigh != null, "RightThigh is null");
            Assert(Pelvis != null, "Pelvis is null");
            Assert(Chest != null, "Chest is null");

            Assert(Chest.IsOffspringOf(Pelvis), $"Chest ({Chest.name}) is not a child of {Pelvis.name}");
            Assert(LeftUpperArm.IsOffspringOf(Chest), $"LeftUpperArm ({LeftUpperArm.name}) is not a child of {Chest.name}");
            Assert(RightUpperArm.IsOffspringOf(Chest), $"RightUpperArm ({RightUpperArm.name}) is not a child of {Chest.name}");
            Assert(LeftThigh.IsOffspringOf(Pelvis), $"LeftThigh ({LeftThigh.name}) is not a child of {Pelvis.name}");
            Assert(RightThigh.IsOffspringOf(Pelvis), $"RightThigh ({RightThigh.name}) is not a child of {Pelvis.name}");
        }

        private void OnEnable() {
            AssertHierarchy();
            InitBoneMap();

            CurrentDeltaRotation = Vector3.zero;
        }



        void InitBoneMap() {
            Spines = TransformUtils.GetPathTransforms(Chest, Pelvis, false, false);

            LeftUpperArmBone = new Bone { Transform = LeftUpperArm};
            RightUpperArmBone = new Bone { Transform = RightUpperArm};
            LeftThighBone = new Bone { Transform = LeftThigh};
            RightThighBone = new Bone { Transform = RightThigh};
            PelvisBone = new Bone { Transform = Pelvis};
            SpinesBone = Spines.Select(s => new Bone { Transform = s}).ToArray();
            ChestBone = new Bone { Transform = Chest};

            var boneList = new List<Bone>();
            boneList.Add(LeftUpperArmBone);
            boneList.Add(RightUpperArmBone);
            boneList.Add(LeftThighBone);
            boneList.Add(RightThighBone);
            boneList.Add(PelvisBone);
            boneList.AddRange(SpinesBone);
            boneList.Add(ChestBone);

            AllBones = boneList.ToArray();
            LimbRoots = new[] { LeftUpperArmBone, RightUpperArmBone, LeftThighBone, RightThighBone };

            TransformUtils.SortByHierarchy(AllBones, b => b.Transform);

        }

        private void LateUpdate() {
            // update forward leaning
            foreach (var bone in LimbRoots) {
                bone.RawLocalPosition = this.transform.InverseTransformPoint(bone.Transform.position);
                bone.RawWorldPosition = bone.Transform.position;
                bone.RawWorldRotation = bone.Transform.rotation;
            }

            Vector3 rawLocalShoulderMidPoint = (LeftUpperArmBone.RawLocalPosition + RightUpperArmBone.RawLocalPosition) / 2;
            Vector3 rawLocalHipMidPoint = (LeftThighBone.RawLocalPosition + RightThighBone.RawLocalPosition) / 2;

            Vector3 shoulderMidPoint = (LeftUpperArmBone.RawWorldPosition + RightUpperArmBone.RawWorldPosition) / 2;
            Vector3 hipMidPoint = (LeftThighBone.RawWorldPosition + RightThighBone.RawWorldPosition) / 2;
            
            Vector3 groundShoulderMidPoint = ProjectOnGroundOffseted(shoulderMidPoint, rawLocalShoulderMidPoint.y);
            Vector3 groundHipMidPoint = ProjectOnGroundOffseted(hipMidPoint, rawLocalHipMidPoint.y);
            Vector3 groundCenter = (groundShoulderMidPoint + groundHipMidPoint) / 2;

            Quaternion targetLeanDeltaRotation = Quaternion.FromToRotation(shoulderMidPoint - hipMidPoint, groundShoulderMidPoint - groundHipMidPoint);
            Vector3 targetLeanDeltaRotVec = targetLeanDeltaRotation.ToRotVec();
            CurrentDeltaRotation = Vector3.SmoothDamp(CurrentDeltaRotation, targetLeanDeltaRotVec, ref CurrentDeltaRotDeri, AdaptationTime);
            Quaternion leanDeltaRotation = MathExtensions.RotVecToQuat(CurrentDeltaRotation);

            PelvisBone.Transform.rotation = leanDeltaRotation * PelvisBone.Transform.rotation;

            // recenter
            Vector3 center = (LeftUpperArmBone.Transform.position + RightUpperArmBone.Transform.position + LeftThighBone.Transform.position + RightThighBone.Transform.position) / 4;
            Vector3 targetDeltaPos = groundCenter - center;
            CurrentDeltaPos = Vector3.SmoothDamp(CurrentDeltaPos, targetDeltaPos, ref CurrentDeltaPosDeri, AdaptationTime);
            PelvisBone.Transform.position += CurrentDeltaPos;

            // make sure limbs are not rotated
            foreach (var limbRoot in LimbRoots) {
                limbRoot.Transform.rotation = limbRoot.RawWorldRotation;
            }


        }



        RaycastHit[] _RaycastHits = new RaycastHit[16]; // Preallocate a reasonable buffer
        struct RaycastHitComparer : IComparer<RaycastHit> {
            public int Compare(RaycastHit a, RaycastHit b) {
                return a.distance.CompareTo(b.distance);
            }
            public static readonly RaycastHitComparer Comparer = new RaycastHitComparer();
        }
        
        Vector3 ProjectOnGroundOffseted(Vector3 point, float estimateDist) {
            Vector3 groundPoint = ProjectOnGround(point, estimateDist);
            groundPoint.y += estimateDist;
            return groundPoint;
        }

        Vector3 ProjectOnGround(Vector3 point, float estimateDist) {
            // Use non-allocating RaycastNonAlloc to get all hits and filter out self-hit
            var ray = new Ray(point, Vector3.down);
            int hitCount = Physics.RaycastNonAlloc(ray, _RaycastHits, estimateDist + GroundToleranceDist, GroundLayer, QueryTriggerInteraction.Ignore);
            if(hitCount > 0)
                System.Array.Sort(_RaycastHits, 0, hitCount, RaycastHitComparer.Comparer);

            // Filter hits to find the first valid ground hit
            for (int i = 0; i < hitCount; i++) {
                // Skip hits on the same object
                if (_RaycastHits[i].collider.transform.IsOffspringOf(this.transform)) 
                    continue;

                // Check if the hit is within the tolerance distance
                if (Mathf.Abs(_RaycastHits[i].distance - estimateDist) < GroundToleranceDist)
                    return _RaycastHits[i].point;
            }

            // If no valid hit found, return the estimated point
            return point - Vector3.up * estimateDist;
        }

    }
}
