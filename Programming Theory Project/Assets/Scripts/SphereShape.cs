using UnityEngine;

// INHERITANCE
public class SphereShape : Shape
{
    // POLYMORPHISM
    public override void DisplayText()
    {
        Debug.Log("You clicked the sphere.");
    }
}