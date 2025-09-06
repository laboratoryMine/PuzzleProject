using UnityEngine;

public interface IlaserReflective 
{
    public void Reflect(LaserBeam laser, Ray incomingRay, RaycastHit hitInfo);
}
