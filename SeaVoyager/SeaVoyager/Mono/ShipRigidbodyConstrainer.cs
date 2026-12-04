using UnityEngine;

namespace SeaVoyager.Mono;

public class ShipRigidbodyConstrainer : MonoBehaviour
{
    private const float DepthTolerance = 0.1f;
    private const float RotationTolerance = 0.4f;
    private const float BreakRotationConstraintRequirementDegrees = 10f;

    private bool _lockedInRotation;
    
    public Rigidbody rb;
    public WorldForces wf;
    
    private void Update()
    {
        rb.constraints = GetConstraints();
    }

    private RigidbodyConstraints GetConstraints()
    {
        RigidbodyConstraints constraint = RigidbodyConstraints.None;
        
        if (Mathf.Abs(rb.position.y - (wf.waterDepth - 0.11f)) < DepthTolerance) // 11 cm deeper to ensure it has underwater drag
            constraint |= RigidbodyConstraints.FreezePositionY;
        
        var rotation = transform.eulerAngles;
        bool xAligned = Mathf.Abs(Mathf.DeltaAngle(rotation.x, 0f)) < RotationTolerance;
        bool zAligned = Mathf.Abs(Mathf.DeltaAngle(rotation.z, 0f)) < RotationTolerance;

        if (_lockedInRotation)
        {
            if (!xAligned || !zAligned)
            {
                _lockedInRotation = false;
                return constraint;
            }
            constraint |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }
        else if (xAligned && zAligned)
        {
            constraint |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            _lockedInRotation = true;
        }
        
        return constraint;
    }
}