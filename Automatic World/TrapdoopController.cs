using System;
using UnityEngine;

public class TrapdoorController : MonoBehaviour
{
    public bool isOpen = false;
    public float OpenAngle = 90f;
    public float rotationSpeed = 120f;
    private System.Random rand = new System.Random();

    private void Start()
    {
    }

    void Update()
    {
        Quaternion targetRotation;
        if (isOpen)
        {
            targetRotation = Quaternion.Euler(OpenAngle, 0, 0);
            //Debug.Log("Botola aperta!");
        }
        else
        {
            targetRotation = Quaternion.identity;
            //Debug.Log("Botola chiusa.");
        }
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}