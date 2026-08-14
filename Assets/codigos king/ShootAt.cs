using UnityEngine;

public class ShootAt : MonoBehaviour
{
    public ParticleSystem particleSystem;

    public Vector3 point;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            point = hit.point;
        }

        if (Input.GetButtonDown("Fire1"))
        {
            // Calcula a direção SEMPRE a partir do centro do Player
            Vector3 dir = point - transform.position;

            dir.y = 0f;

            if (dir != Vector3.zero)
            {
                dir.Normalize();

                // Rotaciona o tiro para o mouse
                particleSystem.transform.forward = dir;

                // Coloca o tiro na frente do Player
                particleSystem.transform.position =
                    transform.position + dir * 0.5f;

                particleSystem.Emit(1);
            }
        }
    }
}