using UnityEngine;

public class IA : MonoBehaviour
{
    public GameObject Target;
   Rigidbody body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody>();
       
    }

    // Update is called once per frame
    void FixeUpdate()
    {
        Vector3 dir = Target.transform.position - transform.position;

        body.AddForce (dir);
    }

    private void OnParticleCollision(GameObject other)
    {

        Destroy(gameObject);
    }
}
