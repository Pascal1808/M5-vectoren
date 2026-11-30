using System;
using Unity.VisualScripting;
using UnityEngine;

public class M6Les1 : MonoBehaviour
{
    [SerializeField] private Transform[] Points;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private MeshFilter meshFilter;

    Mesh mesh;
    Matrix3x3 matrix;

    void Start()
    {
        //matrix = new Matrix3x3;
        mesh = new Mesh();
        meshFilter.mesh = mesh;
    }

    void Update()
    {
        matrix = new Matrix3x3(Points[0].position.x, Points[1].position.x,Points[2].position.x,
                               Points[0].position.y, Points[1].position.y, Points[2].position.y, 
                               1,1,1);  
        mesh.vertices = new Vector3[] { Points[0].position, Points[1].position, Points[2].position};
        mesh.triangles = new int[] {0, 1, 2};
        mesh.RecalculateNormals();

        if(matrix.Determinant() < 0)
        meshRenderer.material.color = Color.green;
        else
        meshRenderer.material.color = Color.red;
    }
}
