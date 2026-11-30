using UnityEngine;

public class SimpleMover : MonoBehaviour
{
    public Transform target;
    public float speed = 2f;

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
    }
}
