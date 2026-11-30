using UnityEngine;


[RequireComponent(typeof(VoxelWorld))]
public class WorldEntryVoxel : MonoBehaviour
{
    private VoxelWorld mondo = new VoxelWorld();
    private void Start()
    {
        mondo.BuildWorld();
    }
}
