
using UnityEngine;

namespace SaccFlightAndVehicles
{
    /// <summary>
    /// Forces and torques that ignore mass, for Unity 6.
    /// </summary>
    /// <remarks>
    /// VRChat's "Upgrading Projects to Unity 6" guide says ForceMode.Acceleration and
    /// ForceMode.VelocityChange no longer act as they did, for every AddForce and AddTorque
    /// method, and that scripts must use the modes that take mass instead. These give what the
    /// old modes gave in Unity 2022 through ForceMode.Force and ForceMode.Impulse:
    /// a force times the mass, a torque through the inertia tensor.
    /// "instant" false stands for Acceleration, true for VelocityChange.
    /// </remarks>
    public static class SaccForce
    {
        /// <summary>The torque that turns the body at this angular acceleration, both in world axes.</summary>
        public static Vector3 TorqueFor(Rigidbody rb, Vector3 angularAcceleration)
        {
            Quaternion principal = rb.rotation * rb.inertiaTensorRotation;
            return principal * Vector3.Scale(rb.inertiaTensor, Quaternion.Inverse(principal) * angularAcceleration);
        }

        public static void AddForce(Rigidbody rb, Vector3 acceleration, bool instant)
        {
            rb.AddForce(acceleration * rb.mass, instant ? ForceMode.Impulse : ForceMode.Force);
        }

        public static void AddRelativeForce(Rigidbody rb, Vector3 acceleration, bool instant)
        {
            rb.AddRelativeForce(acceleration * rb.mass, instant ? ForceMode.Impulse : ForceMode.Force);
        }

        public static void AddTorque(Rigidbody rb, Vector3 angularAcceleration, bool instant)
        {
            rb.AddTorque(TorqueFor(rb, angularAcceleration), instant ? ForceMode.Impulse : ForceMode.Force);
        }

        public static void AddRelativeTorque(Rigidbody rb, Vector3 angularAcceleration, bool instant)
        {
            rb.AddTorque(TorqueFor(rb, rb.rotation * angularAcceleration), instant ? ForceMode.Impulse : ForceMode.Force);
        }

        /// <summary>
        /// As the old modes did at a point: the body gains the acceleration, and turns at the
        /// point's arm from the centre of mass crossed with it, whatever its inertia.
        /// </summary>
        public static void AddForceAtPosition(Rigidbody rb, Vector3 acceleration, Vector3 position, bool instant)
        {
            ForceMode mode = instant ? ForceMode.Impulse : ForceMode.Force;
            rb.AddForce(acceleration * rb.mass, mode);
            rb.AddTorque(TorqueFor(rb, Vector3.Cross(position - rb.worldCenterOfMass, acceleration)), mode);
        }
    }
}
