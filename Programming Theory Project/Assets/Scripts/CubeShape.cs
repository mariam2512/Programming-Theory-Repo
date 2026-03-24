using UnityEngine;

// INHERITANCE
public class CubeShape : Shape
{
    // POLYMORPHISM
    public override void DisplayText()
    {
        Debug.Log("You clicked the cube.");
    }
}