using System;
using UnityEngine;

public class M6Les4 : MonoBehaviour
{
    [SerializeField] Transform sun;
    [SerializeField] Transform mercury;
    [SerializeField] Transform venus;
    [SerializeField] Transform earth;
    [SerializeField] Transform mars;
    [SerializeField] Transform moon;

    [SerializeField] float angularVelocityMercury = -0.2f;
    float angleMercury = 0f;
    float RMercury = 1f;

    [SerializeField] float angularVelocityVenus = -0.3f;
    float angleVenus = 1f;
    float RVenus = 2f;

    [SerializeField] float angularVelocityEarth = -0.25f;
    float angleEarth = 0f;
    float REarth = 3f;

    [SerializeField] float angularVelocityMars = -0.3f;
    float angleMars = 0f;
    float RMars = 4f;

    [SerializeField] float angularVelocitymoon = 1f;
    float angleMoon = 0f;
    

    void Start()
    {
        
    }

    void Update()
    {
        mercury.position = polarCoordinate(RMercury, angleMercury);
        angleMercury += angularVelocityMercury * Time.deltaTime;

        venus.position = polarCoordinate(RVenus, angleVenus);
        angleVenus += angularVelocityVenus * Time.deltaTime;

        earth.position = polarCoordinate(REarth, angleEarth);
        angleEarth += angularVelocityEarth * Time.deltaTime;

        mars.position = polarCoordinate(RMars , angleMars);
        angleMars += angularVelocityMars * Time.deltaTime;

        moon.position = earth.position + polarCoordinate(-0.5f, angleMoon);
        angleMoon += angularVelocitymoon * Time.deltaTime;
    }


    private Vector3 polarCoordinate(float R, float angle)
    {
        float x = R * Mathf.Cos(angle);
        float y = R * Mathf.Sin(angle);

        return new Vector3(x, y, 0f);

    }

}
