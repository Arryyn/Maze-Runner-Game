
using UnityEngine;

public class CubeController : MonoBehaviour
{
    public float movementSpeed = 2f;
    public float movementDistance = 3f;
    public Vector3 startPos;
    // Update is called once per frame
    void Start()
    {
        startPos = transform.position; // current Start position of object
    }
    void Update()
    {
        Vector3 targetPosition = new Vector3(0f, 0f, Mathf.PingPong(Time.time * movementSpeed, movementDistance));
        transform.position = startPos + targetPosition;
    }
}
