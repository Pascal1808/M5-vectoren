using UnityEngine;
 
 
public class les4 : MonoBehaviour
{
    [SerializeField] Transform Ball;
    Vector3 velocity = new Vector3 (2 ,5,0);
    Vector2 minScreen, maxScreen;
     Matrix2X2 ReflectInXAxis;
     Matrix2X2 ReflectInYAxis;
    void Start()
    {
        ReflectInXAxis = new Matrix2X2(1, 0, 0, -1);
        ReflectInYAxis = new Matrix2X2(-1, 0, 0, 1);
        minScreen = Camera.main.ScreenToWorldPoint(Vector2.zero);
        maxScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width,Screen.height));
    }
 
    // Update is called once per frame
    void Update()
    {
       transform.position += velocity * Time.deltaTime;
       if(Ball.position.y > maxScreen.y || Ball.position.y < minScreen.y)
        {
            velocity = ReflectInXAxis.Multiply(velocity);
        }
       
        transform.position += velocity * Time.deltaTime;
       if(Ball.position.x > maxScreen.x || Ball.position.x < minScreen.x)
        {
            velocity = ReflectInYAxis.Multiply(velocity);
        }
    }
}
 