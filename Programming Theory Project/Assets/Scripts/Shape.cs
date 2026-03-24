using UnityEngine;

public class Shape : MonoBehaviour
{
    // ENCAPSULATION
    [SerializeField] private string shapeName;
    public string ShapeName
    {
        get { return shapeName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                shapeName = value;
            }
        }
    }

    // ABSTRACTION
    public void OnMouseDown()
    {
        DisplayText();
    }

    public virtual void DisplayText()
    {
        Debug.Log("This is a shape.");
    }
}