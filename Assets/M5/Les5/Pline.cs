using UnityEngine;
 
public class Pline : MonoBehaviour
{
    [SerializeField] LineRenderer lineRenderer;
    public Vector3 supportVector = new Vector3(0,0,0);
    public Vector3 directionVector = new Vector3(1, 2, 0);
    public float parameter;
    public Color lineColor = Color.white;
    void Start()
    {
       lineRenderer.startColor = lineColor;
       lineRenderer.endColor = lineColor;
    }
 
    void Update()
    {
        directionVector.Normalize();
        lineRenderer.SetPosition(0, supportVector -20 * directionVector);
        lineRenderer.SetPosition(1, supportVector +20 * directionVector);
    }
    public Vector3 intersectionPoint(Pline otherLine)
    {
        Matrix2X2 matrix = new Matrix2X2 (directionVector.x, -otherLine.directionVector.x, directionVector.y, -otherLine.directionVector.y);
        float determinant = matrix.Determinant();
 
        if (determinant == 0)
        {
            Debug.Log("Lines are parallel, no intersection point.");
            return Vector3.zero;
        }
 
        float a = otherLine.supportVector.x - supportVector.x;
        float b = otherLine.supportVector.y - supportVector.y;
 
        float c = -otherLine.directionVector.x;
        float d = -otherLine.directionVector.y;
 
        Matrix2X2 matrix2X2 = new Matrix2X2(a, c, b, d);
        float t1 = matrix2X2.Determinant() / determinant;
 
        Vector3 intersection = supportVector + t1 * directionVector;
        return intersection;
    }

    public void setColor(Color color)
    {
        lineRenderer.startColor = color;
        lineRenderer.endColor = color;
    }
}
