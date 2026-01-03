using UnityEngine;

public class ButtonCode : MonoBehaviour
{
    public pidScript circleScript;  // Reference to your circle's script
    public float resetValue = -5f; // Variable to hold the reset value
    // This method will be called by the button
    public void ResetCircle()
    {
        if (circleScript != null && circleScript.myRigidBody != null)
        {
            circleScript.myRigidBody.linearVelocity = Vector2.zero;
            circleScript.myRigidBody.position = new Vector2(resetValue, 0f);
            circleScript.dKick = true;
            Debug.Log("Circle reset to initial position and velocity.");
        }
        else
        {
            Debug.LogWarning("Circle or Rigidbody2D not assigned!");
        }
    }
}
