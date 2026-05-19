using UnityEngine;

public class RampAccelerator : MonoBehaviour
{
    public float accelerationForce = 10f;
    public Vector3 accelerationDirection = Vector3.forward;
}

public class BoostPad : MonoBehaviour
{
    public float boostForce = 15f;
}