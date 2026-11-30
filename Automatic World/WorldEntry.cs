using UnityEngine;

[RequireComponent (typeof(WorldBuilder))]
public class WorldEntry : MonoBehaviour 
{
    private void Start()
    {
        Debug.Log("Avvio costruzione del mondo...");
        WorldBuilder builder = GetComponent<WorldBuilder> ();
        builder.Pavimento();
        //builder.BuildWorld();
        //Debug.Log("Mondo costruito");
    }
}