using NUnit.Framework.Constraints;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PatrolCharacter : MonoBehaviour
{
    public Transform[] points = new Transform[8];
    public Transform[] walkers = new Transform[7];
    public float speed = 2f;
    public float arrivalDistance = 0.05f;
    private Transform currentTarget;
    private System.Random rand = new();

    void Start()
    {
        currentTarget = points[rand.Next(8)];
    }
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);
        float distance = Vector3.Distance(transform.position, currentTarget.position);
        if (distance < arrivalDistance)
        {
            ChangeTarget();
        }
    }
    
    public Transform GetTarget()
    {
        return currentTarget;
    }
    
    void OnTriggerEnter(Collider collider)
    {
        GameObject otherObj = collider.gameObject;
        //Debug.Log("Triggered with: " + otherObj + ", in posizione: " + transform.position);
        if (!otherObj.name.StartsWith("Walker"))
        {
            //Debug.Log(transform.name + " sta toccando " + otherObj);
            ChangeTarget();
        }
        else if (otherObj.GetComponent<PatrolCharacter>())
        {
            ChangeTarget();
        }
    }
    private void ChangeTarget()
    {
        int k = 0;
        while ((points[k = rand.Next(8)]) == currentTarget)
        {}
        currentTarget = points[k];
    }
}