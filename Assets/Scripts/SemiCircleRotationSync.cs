using UnityEngine;

public class SemiCircleRotationSync : MonoBehaviour
{
    private Transform semiCircle;
    private Transform circleOutline;
    private Quaternion initialWorldRotation;

    private void Start()
    {
        semiCircle = GetComponent<Transform>();
        circleOutline = semiCircle.parent;
        
        // Store the initial world rotation of SemiCircle
        initialWorldRotation = semiCircle.rotation;
    }

    private void LateUpdate()
    {
        // Keep SemiCircle's world rotation fixed (no rotation relative to ground)
        semiCircle.rotation = initialWorldRotation;
    }
}
