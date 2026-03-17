using UnityEngine;
using UnityEngine.InputSystem;

public class MouseThrowSphere : MonoBehaviour
{
    public GameObject spherePrefab;
    public float throwForce = 20f;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            SpawnSphereAtMouse();
        }
    }

    void SpawnSphereAtMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            // Spawn exactly where the mouse hits
            GameObject sphere = Instantiate(spherePrefab, hit.point, Quaternion.identity);

            Rigidbody rb = sphere.GetComponent<Rigidbody>();

            if (rb != null)
            {
                // Throw in the direction of the ray
                rb.AddForce(ray.direction * throwForce, ForceMode.Impulse);
            }
        }
    }
}