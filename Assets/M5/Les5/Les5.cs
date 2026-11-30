using System;
using UnityEngine;
 
public class Les5 : MonoBehaviour
{
   
   [SerializeField]Transform A;
   [SerializeField]Transform B;
   [SerializeField]Transform C;
   [SerializeField]Transform D;
   [SerializeField]Transform S;
 
   
   [SerializeField]Pline line1;
   [SerializeField]Pline line2;
    void Start()
    {
       
    }
 
    // Update is called once per frame
    void Update()
    {
       line1.supportVector = A.position;
       line1.directionVector = B.position - A.position;
 
       line2.supportVector = C.position;
       line2.directionVector = D.position - C.position;
       S.position = line1.intersectionPoint(line2);
    }
}
 
