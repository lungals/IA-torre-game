using UnityEngine;

public class IABehavior : MonoBehaviour
{
    public GameObject target;
    Rigidbody body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody>();
       
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 dir = target.transform.position - transform.position;

        body.AddForce (dir);
        
    }

    private void OnParticleCollision(GameObject other)
    {

        Destroy(gameObject);
        
    }
}
