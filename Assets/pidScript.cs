using UnityEngine;


public class pidScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float pModifier;
    public float iModifier;
    public float dModifier;
    public float maxIForce;
    public float IntegralFreeze;
    public float constantForce;
    public float desiredPos;
    public string breakMessage = "Stop here!!!";
    public float pForce;
    public float iForce;
    public float dForce;
    
    public float dMaxTracker;
    public float lastPos;
    public float LastDesiredPos;

    public midPointScript midPoint;
    public bool dKick;
    public float integralStored;
    public bool testy = true;
    
    void Start()

    {
        myRigidBody.gravityScale = 0;
        myRigidBody.transform.position = new Vector2(-5, 0);
        pModifier = 1000f;
        iModifier = 100f;
        dModifier = 200f;
        constantForce = 0f;
        desiredPos = 0;
        LastDesiredPos = desiredPos;
        dKick = true;
        maxIForce = 2000f;
        IntegralFreeze = 0.03f;
        

    }

    // Update is called once per frame
    void Update()
    {
        
        //calculate distance
        float error = desiredPos - myRigidBody.position.x;
        float absError = Mathf.Abs(error);
        float d;
        if (myRigidBody.position.x > 0.1f && testy)
        {
            Debug.Log("over 0.01f");
            testy = false;
        }
        //apply constant force
        myRigidBody.AddForce(new Vector2(constantForce * Time.deltaTime, 0));


        //integral force calculation
        integralStored += error * Time.deltaTime;
        if (absError <= IntegralFreeze)
        {
            integralStored = integralStored*(absError/IntegralFreeze);
        }
        //float error = myRigidBody.position.x;
        //derivative force calculation
        if (LastDesiredPos != desiredPos)
        {
            midPoint.transform.position = new Vector2(desiredPos, 0);
            dKick = true;
        }
        LastDesiredPos = desiredPos;
        if (dKick)
        {
            d = 0;
            dKick = false;
        }
        else
        {
            d =  ((myRigidBody.position.x - lastPos) / Time.deltaTime);
        }
        lastPos = myRigidBody.position.x;
        // if (d > dMaxTracker || d < -dMaxTracker)
        // {
        //     dMaxTracker = d;
        //     Debug.Log("D maxed out at " + dMaxTracker);
        // }

        //proportional and derivative force calculation
        dForce = -d * dModifier;
        iForce = integralStored * iModifier;
        if (iForce > maxIForce) { iForce = maxIForce; }
        if (iForce < -maxIForce) { iForce = -maxIForce; }
        pForce = error * pModifier;
        float totalForce = pForce + iForce + dForce;

        //apply forces
        //angle += speed * Time.deltaTime;
        myRigidBody.AddForce(new Vector2(totalForce, 0) * Time.deltaTime);
        
        
        

        
    }
}
