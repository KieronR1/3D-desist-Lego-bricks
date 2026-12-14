using UnityEngine;
using UnityEngine.InputSystem;
public class playerpickup : MonoBehaviour
{
    public Transform playerCamera;
    public float reach = 3f;

    void Update()
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        Debug.DrawRay(ray.origin, ray.direction * reach, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, reach, ~0, QueryTriggerInteraction.Ignore))
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
                Debug.Log("Ray hit: " + hit.collider.name + " (tag: " + hit.collider.tag + ")");

            if (hit.collider.CompareTag("pickable") &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                Debug.Log("I can pick up " + hit.collider.name);
            }
        }
    }
}
  