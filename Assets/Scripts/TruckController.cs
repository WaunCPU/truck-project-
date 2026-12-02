using UnityEngine;

public class TruckController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float turnSpeed = 100f;

    private void Update()
    {
        float throttle = Input.GetAxis("Vertical");
        float steer = Input.GetAxis("Horizontal");

        transform.Translate(Vector3.forward * throttle * moveSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up, steer * turnSpeed * Time.deltaTime);
    }
}
