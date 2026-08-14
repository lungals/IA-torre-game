using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Spawn spawn;

    void Start()
    {
        spawn = FindFirstObjectByType<Spawn>();
    }

    private void OnParticleCollision(GameObject other)
    {
        if (other.GetComponent<ParticleSystem>() != null)
        {
            Die();
        }
    }

    private void Die()
    {
        if (spawn != null)
        {
            spawn.RegisterKill();
        }

        Destroy(gameObject);
    }
}