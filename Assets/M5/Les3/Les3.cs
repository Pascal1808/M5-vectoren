using UnityEngine; 

public class Les3 : MonoBehaviour
{
    [SerializeField] Transform A;
    [SerializeField] Transform B;

    [SerializeField] LineRenderer line;

    [SerializeField] GVector GVectorA;
    [SerializeField] GVector GVectorB;

    public Vector3 supportvector;
    public Vector3 directionVector;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        supportvector = new Vector3(A.position.x, A.position.y, 0);
        GVectorA.vector = supportvector;

        directionVector = B.position - A.position;
        directionVector = directionVector.normalized;
        GVectorB.transform.localPosition = new Vector3(A.position.x, A.position.y, 0);
        GVectorB.vector = directionVector;

        line.SetPosition(0, supportvector + -20*directionVector);
        line.SetPosition(1, supportvector + 20 * directionVector);
    }
}
