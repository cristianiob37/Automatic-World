using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class TrapdoorProximitySensor : MonoBehaviour 
{
    public Transform[] target = new Transform[5];
    public TrapdoorController trapdoor;
    public float activationDistance = 2f;

    void Update()
    {
        float targetPiuVicino = Vector3.Distance(transform.position, target[0].position);
        int indice = 0;
        for (int i = 0; i < target.Length; i++)
        {
            if(targetPiuVicino > Vector3.Distance(transform.position, target[i].position))
            {
                targetPiuVicino = Vector3.Distance(transform.position, target[i].position);
                indice = i;
            }
        }
        float distance = Vector3.Distance(transform.position, target[indice].position);

        if (distance < activationDistance)
        {
            Debug.Log("un pipinotto si sta avvicinando" + trapdoor.name + "at : ");
            trapdoor.isOpen = true;
        } else
        {
            //Debug.Log("un pipinotto si sta allontanando");
            trapdoor.isOpen = false;
        }
    }
}