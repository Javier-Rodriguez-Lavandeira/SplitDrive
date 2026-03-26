using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform target;
    public Vector3 offset = new Vector3(0, 15f, -10f);
    public float followSpeed = 5f;

    private void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset ;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
    }

}
