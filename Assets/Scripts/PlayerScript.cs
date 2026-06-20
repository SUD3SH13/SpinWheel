using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    Animator animator;
    [SerializeField] private GameObject giantWheelCentre;
    [SerializeField] private GameObject semiCircle;
    [SerializeField] private float combinedLinearSpeed = 2f;
    [SerializeField] private float combinedAngularSpeed = 180f;
    float playerAngle;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            animator.SetTrigger("Jump");
            
        }
    }

    private void CalculateAndDisplayAngle()
    {
        if (giantWheelCentre == null || semiCircle == null)
        {
            Debug.LogWarning("GiantWheelCentre or SemiCircle is not assigned!");
            return;
        }

        Vector3 centrePos = giantWheelCentre.transform.position;
        Vector3 semiCirclePos = semiCircle.transform.position;
        
        Vector3 direction = semiCirclePos - centrePos;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        Debug.Log("Angle between GiantWheelCentre and SemiCircle: " + angle + " degrees");

        playerAngle = angle;
    }

    private void ApplyWheelVelocity()
    {
        CalculateAndDisplayAngle();
        Rigidbody2D wheelRb = giantWheelCentre.GetComponent<Rigidbody2D>();
        if (wheelRb == null)
        {
            Debug.LogWarning("GiantWheelCentre does not have a Rigidbody2D!");
            return;
        }

        // Normalize angle to -180 to 180 range
        if (playerAngle > 180) playerAngle -= 360;
        if (playerAngle < -180)     playerAngle += 360;

        // Check if angle is in quadrant 1 or 4 (-90 to 90): add right velocity with clockwise rotation
        if (playerAngle >= -90 && playerAngle <= 90)
        {
            Vector2 currentVelocity = wheelRb.linearVelocity;
            wheelRb.linearVelocity = currentVelocity + new Vector2(combinedLinearSpeed, 0);
            wheelRb.angularVelocity -= combinedAngularSpeed;  // Add clockwise rotation
            Debug.Log("Adding RIGHT velocity with CLOCKWISE rotation (low combined speed)");
        }
        // Quadrant 2 and 3 (90 to 270 or -90 to -180): add left velocity with counter-clockwise rotation
        else
        {
            Vector2 currentVelocity = wheelRb.linearVelocity;
            wheelRb.linearVelocity = currentVelocity + new Vector2(-combinedLinearSpeed, 0);
            wheelRb.angularVelocity += combinedAngularSpeed;  // Add counter-clockwise rotation
            Debug.Log("Adding LEFT velocity with COUNTER-CLOCKWISE rotation (low combined speed)");
        }
    }
}
