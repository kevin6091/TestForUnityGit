using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using System.Linq;
using UnityEngine.UIElements;


namespace Symphonie.Capybara {
    [RequireComponent(typeof(CapybaraMovement))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class CapybaraAIController : MonoBehaviour
    {
        public enum BehaviorType {
            None,
            Wander,
            Follow,
        }

        [Tooltip("AI Behavior. \nYou can set it to 'None' and set 'TargetPosition' to manually control it.")]
        public BehaviorType AIBehavior = BehaviorType.Wander;

        [Header("Wander")]
        public float MinWanderInterval = 2.0f;
        public float MaxWanderInterval = 5.0f;

        [Tooltip("Minimum distance of the new waypoint from the current position each time it changes")]
        public float MinWanderDistance = 2;
        [Tooltip("Maximum distance of the new waypoint from the current position each time it changes")]
        public float MaxWanderDistance = 5;
        
        [Tooltip("Distance relative to the starting position. The character will not wander outside this range")]
        public float WanderRange = 10;

        public float WanderSpeed = 0.5f;

        [Tooltip("Chance to just do nothing for a while")]
        [Range(0,1)]
        public float WanderIdleChance = 0.3f;


        [Header("Follow")]
        public Transform FollowTarget;
        public float FollowDistance = 2;
        public float FollowRepathTime = 0.5f;


        CapybaraMovement Movement;
        NavMeshAgent Agent;

        BehaviorType CurrentBehavior = BehaviorType.None;




        private void Awake() {
            Movement = GetComponent<CapybaraMovement>();

            Agent = GetComponentInChildren<NavMeshAgent>();
            Agent.updatePosition = false;
            Agent.updateRotation = false;
        }


        static Vector3 Flatten(Vector3 v3) {
            v3.y = 0;
            return v3;
        }

        IEnumerator AIBehavior_Wander() {
            Vector3 startPosition = this.transform.position;

            float maxDist = WanderRange;
            while (true) {
                // try to find a valid destination, else wait for next time
                
                bool idle = UnityEngine.Random.value <= WanderIdleChance;
                if (idle) {
                    Agent.destination = transform.position;
                }
                else {
                    for (int i = 0; i < 3; ++i) {
                        float waypointDist = UnityEngine.Random.Range(MinWanderDistance, MaxWanderDistance);
                        Vector3 newPos = transform.position;

                        for(int j=0; j<32; ++j) {
                            newPos = transform.position + Flatten(Random.onUnitSphere).normalized * waypointDist;
                            if(Vector3.Distance(newPos, startPosition) < WanderRange) 
                                break;
                        }

                        if (UnityEngine.AI.NavMesh.SamplePosition(newPos, out var hit, maxDist / 2, -1)) {
                            Agent.destination = hit.position;
                            break;
                        }
                    }
                }

                yield return new WaitForSeconds(Random.Range(MinWanderInterval, MaxWanderInterval));
            }
        }
        IEnumerator AIBehavior_Follow() {
            // prevent re-path at the same time
            yield return new WaitForSeconds(Random.value * 2);

            while (true) {
                // try to find a valid destination, else wait for next time
                for (int i = 0; i < 3; ++i) {
                    if (UnityEngine.AI.NavMesh.SamplePosition(FollowTarget.position, out var hit, 4, -1)) {
                        if (Vector3.Distance(hit.position, transform.position) < FollowDistance) {
                            Agent.ResetPath();
                            Agent.isStopped = true;                            
                        }
                        else {
                            var dest = Vector3.ClampMagnitude(transform.position - hit.position, FollowDistance) + hit.position;
                            Agent.isStopped = false;
                            Agent.destination = dest;
                        }                        
                        break;
                    }
                }

                // 5% chance to take a nap
                float waitTime = FollowRepathTime;
                if (Random.value < 0.05f) {
                    waitTime = 10;
                    Agent.ResetPath();
                }
                    
                yield return new WaitForSeconds(FollowRepathTime);
            }
        }


        Coroutine BehaviorCoroutine;
        void UpdateBehavior() {
            if(CurrentBehavior != this.AIBehavior) {
                if(BehaviorCoroutine != null)
                    StopCoroutine(BehaviorCoroutine);
                
                if(this.AIBehavior == BehaviorType.Follow && FollowTarget == null) {
                    Debug.LogWarning($"{this.gameObject.name}: No target to follow.");
                    this.AIBehavior = BehaviorType.None;
                }

                switch (this.AIBehavior) {
                    case BehaviorType.Wander:
                        BehaviorCoroutine = StartCoroutine(AIBehavior_Wander());
                        break;
                    case BehaviorType.Follow:
                        BehaviorCoroutine = StartCoroutine(AIBehavior_Follow());
                        break;
                    case BehaviorType.None:
                        break;
                }
                CurrentBehavior = AIBehavior;
            }


        }

        private void Update() {
            UpdateBehavior();

            float dspeed = Agent.desiredVelocity.magnitude;


            if (dspeed > 0.1f && !Agent.isStopped) {
                Movement.DesiredVelocity = Agent.desiredVelocity;
            }
            else {
                Movement.DesiredVelocity = Vector3.zero;                
            }

            Movement.AimingDirection = Flatten(Movement.DesiredVelocity).normalized;

            Debug.DrawLine(transform.position, transform.position + transform.forward, Color.yellow);
            if (!Agent.isStopped)
                Debug.DrawLine(transform.position, Agent.destination, Color.blue);
            Agent.nextPosition = transform.position;                        
        }



    }
}