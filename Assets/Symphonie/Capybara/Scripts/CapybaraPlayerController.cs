using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Symphonie.Capybara {
    /// <summary>
    /// Controls player movement and aiming for the Capybara character
    /// Handles different input modes for movement and aiming direction
    /// </summary>
    [RequireComponent(typeof(CapybaraMovement))]
    public class CapybaraPlayerController : MonoBehaviour
    {
        /// <summary>
        /// Defines different modes for determining aiming direction
        /// </summary>
        public enum AimingMode {
            /// <summary>Automatically switch between input methods</summary>
            Auto,
            /// <summary>Aim using mouse position on screen</summary>
            MousePosition,
            /// <summary>Aim using input axes</summary>
            InputAxes,
            /// <summary>Aim in the direction of movement</summary>
            MovementDirection,
        }

        [Header("Movement")]
        public InputActionReference MovementAxis;

        [Header("Aiming")]
        [Tooltip("Method used to determine the character's aiming direction")]
        public AimingMode AimingInputMode = AimingMode.Auto;
        [Tooltip("Time taken to smoothly interpolate changes in movement direction")]
        public float MovementDirectionSmoothTime = 0.3f; 
        public InputActionReference AimingAxis;


        CapybaraMovement Movement;
        /// <summary>Current active aiming mode</summary>
        AimingMode CurrentAimingMode;
        AimingMode LastAimingMode;

        /// <summary>Last raw movement direction</summary>
        Vector3 LastMovementDirection;
        /// <summary>Smoothed movement direction</summary>
        Vector3 SmoothMovementDirection;
        Vector3 SmoothMovementDirectionVelocity;


        private void Awake() {
            Movement = GetComponent<CapybaraMovement>();
            CurrentAimingMode = AimingInputMode;
            LastAimingMode = CurrentAimingMode;
        }


        private void Start() {            
            LastMovementDirection = transform.forward;
            SmoothMovementDirection = transform.forward;
            SmoothMovementDirectionVelocity = Vector3.zero;

            MovementAxis?.action.Enable();
            AimingAxis?.action.Enable();
        }


        private void Update() {
            Vector3 inputDirWS = CalcWorldInputVector();
            Movement.DesiredVelocity = inputDirWS * Movement.MaxSpeed;

            // Update smooth movement direction
            if(inputDirWS.magnitude > 0.01f) 
                LastMovementDirection = inputDirWS.normalized;
            else if (this.LastAimingMode != AimingMode.MovementDirection)
                LastMovementDirection = Movement.AimingDirection;

            SmoothMovementDirection = Vector3.SmoothDamp(
                SmoothMovementDirection, LastMovementDirection, ref SmoothMovementDirectionVelocity, MovementDirectionSmoothTime);

            // Calculate aiming directions from different input methods
            Vector3? mouseAimingDir = CalcAimingDirectionByMousePosition();
            Vector3? inputAxesAimingDir = CalcAimingDirectionByInputAxes();

            // Handle automatic aiming mode selection
            if (AimingInputMode == AimingMode.Auto) {
                // Determine current aiming direction based on current mode
                Vector3? currentAimingDir = CurrentAimingMode == AimingMode.MousePosition ? mouseAimingDir : inputAxesAimingDir;
                
                // Suggest a new aiming mode based on available input
                AimingMode suggestedMode = mouseAimingDir.HasValue.CompareTo(inputAxesAimingDir.HasValue) switch {
                    1  => AimingMode.MousePosition,
                    -1 => AimingMode.InputAxes,
                    _  => CurrentAimingMode,
                };

                // Switch aiming mode if current direction is unavailable
                if(!currentAimingDir.HasValue && suggestedMode != CurrentAimingMode) {
                    CurrentAimingMode = suggestedMode;
                    Debug.Log("Switched aiming mode to " + CurrentAimingMode);
                }
            }
            else {
                CurrentAimingMode = AimingInputMode;
            }

            // Determine actual aiming mode
            LastAimingMode = CurrentAimingMode;
            if(LastAimingMode == AimingMode.InputAxes) {
                if(!inputAxesAimingDir.HasValue)
                    LastAimingMode = AimingMode.MovementDirection;
            }

            // Set final aiming direction based on selected mode
            Movement.AimingDirection = LastAimingMode switch {
                AimingMode.MousePosition => mouseAimingDir ?? Vector3.zero,
                AimingMode.InputAxes => inputAxesAimingDir ?? Vector3.zero,
                AimingMode.MovementDirection => SmoothMovementDirection,
                _ => Vector3.zero,
            };
        }

        /// <summary>
        /// Calculate world space input vector based on camera orientation
        /// </summary>
        /// <returns>Normalized input direction in world space</returns>
        Vector3 CalcWorldInputVector() {
            // Get raw input axis values
            Vector2 inputDir = MovementAxis.action.ReadValue<Vector2>();
            
            // Project camera axes onto the horizontal plane
            Vector3 worldX = Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up);
            Vector3 worldZ = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up);
            
            // Combine input axes with world space directions
            return (worldX * inputDir.x + worldZ * inputDir.y).normalized * Mathf.Clamp01(inputDir.magnitude);
        }

        /// <summary>
        /// Calculate aiming direction from input axes
        /// </summary>
        /// <returns>Normalized aiming direction or null if input is minimal</returns>
        Vector3? CalcAimingDirectionByInputAxes(){
            // Get raw input axis values for aiming
            Vector2 inputDir = AimingAxis.action.ReadValue<Vector2>();
            
            // Return null if input is too small
            if(inputDir.magnitude < 0.01f) 
                return null;
            
            // Project camera axes onto the horizontal plane
            Vector3 worldX = Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up);
            Vector3 worldZ = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up);
            
            // Combine input axes with world space directions
            return (worldX * inputDir.x + worldZ * inputDir.y).normalized * Mathf.Clamp01(inputDir.magnitude);
        }

        /// <summary>Tracks the last mouse position to detect changes</summary>
        Vector3 _LastMousePosition = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        
        /// <summary>
        /// Calculate aiming direction based on mouse position
        /// </summary>
        /// <returns>Normalized direction to mouse hit point or null if mouse hasn't moved</returns>
        Vector3? CalcAimingDirectionByMousePosition() {
            // Return null if mouse position hasn't changed
            if (_LastMousePosition == Input.mousePosition)
                return null;
            _LastMousePosition = Input.mousePosition;

            // Create a ray from camera through mouse position
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            
            // Create a ground plane at the character's position
            Plane groundPlane = new Plane(Vector3.up, transform.position);
            
            // Raycast to find intersection with ground plane
            if (groundPlane.Raycast(mouseRay, out float distance)) {
                // Calculate hit point and return normalized direction
                Vector3 hitPoint = mouseRay.GetPoint(distance);
                return (hitPoint - transform.position).normalized;
            }
            return null;
        }
    }
}