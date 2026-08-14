using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Shootit : MonoBehaviour
{

    public ParticleSystem particleStystem; 
    public Vector3 point;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, 100))
            point = ray.origin;

        if (Input.GetButtonDown("Fire1"))
        {

            particleStystem.transform.forward = ray.direction;
            particleStystem.Emit(1);

        }
       
         
        
    }
}
