using UnityEngine;

// INHERITANCE
public class CapsuleShape : Shape
{
    // POLYMORPHISM
    public override void DisplayText()
    {
        Debug.Log("You clicked the capsule.");
    }
}