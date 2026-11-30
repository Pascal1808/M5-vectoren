using UnityEngine;

public class Les2 : MonoBehaviour
{
    [SerializeField] Transform PointA;
    [SerializeField] Transform PointB;
    [SerializeField] Transform PointC;
    //[SerializeField] Pline line1;
    //[SerializeField] GVector vector;
    [SerializeField] Transform hAB;
    [SerializeField] Transform hBC;
    [SerializeField] Transform hCA;

    Matrix2X2 m;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        hAB.position = PointA.localPosition - 0.5f * (PointA.position - PointB.position);
        hBC.position = PointB.position - 0.5f * (PointB.position - PointC.position);
        hCA.position = PointC.position - 0.5f * (PointC.position - PointA.position);

        m = new Matrix2X2(0, -1, 1, 0);
       // line1.supportVector = PointA.position;
        //line1.directionVector = (PointB.position - PointA.position).normalized ;
        
        //vector.vector = line1.directionVector;
        //vector.transform.position = PointA.position + 0.5f * (PointB.position - PointA.position);

        //vector.vector = m.Multiply(line1.directionVector);
    }
}