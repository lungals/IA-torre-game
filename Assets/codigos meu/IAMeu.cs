using UnityEngine;

public class IAMeu : MonoBehaviour
{
    public GameObject target;
    Rigidbody body;

    void Start()
    {
        body = GetComponent<Rigidbody>();

        // Procura automaticamente o Player
        if (target == null)
        {
            target = GameObject.FindGameObjectWithTag("Player");
        }

        if (target == null)
        {
            Debug.LogError("Não encontrei o Player! Verifique se o Cube está com a Tag 'Player'.");
        }
    }

    void FixedUpdate()
    {
        if (target == null)
            return;

        Vector3 dir = target.transform.position - transform.position;

        body.AddForce(dir);
    }

    private void OnParticleCollision(GameObject other)
    {
        Spawn spammer = FindFirstObjectByType<Spawn>();

        if (spammer != null)
        {
            spammer.RegisterKill();
        }

        Destroy(gameObject);
    }
}