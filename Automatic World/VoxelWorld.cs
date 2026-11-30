using JetBrains.Annotations;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class VoxelWorld : MonoBehaviour
{
    public int width = 100;
    public int height = 20;
    public int depth = 100;
    public int surfaceHeight = 2;


    private BlockType[,,] blocks;

    public void BuildWorld()
    {
        //CreateWorldDataProva();
        CreateWorldData2();
        GeneraCase();
        RenderWorld();
    }
    void GeneraCase()
    {
        // genero case dove scelgo
        CreateHouse(10, 10);
        CreateHouse(20, 25);
        CreateHouse(60, 60);
        CreateHouse(30, 70);
        CreateHouse(15, 55);
        CreateHouse(85, 25);
        CreateHouse(67, 10);
        CreateHouse(10, 85);
        CreateHouse(65, 40);
        CreateHouse(45, 45);
    }

    void CreateWorldDataProva()
    {
        blocks = new BlockType[width, height, depth];
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                blocks[x, 0, z] = BlockType.Stone;
                blocks[x, 1, z] = BlockType.Dirt;
                blocks[x, 2, z] = BlockType.Grass;
            }
        }
        //blocks[5, 2, 5] = BlockType.Air;
        //for (int y = 3; y < height; y++)
        //{
        //    blocks[2, y, 2] =
        //    BlockType.Stone;
        //}

    }
    void CreateWorldData2()
    {
        blocks = new BlockType[width, height, depth];
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                //collinetta incrementale 
                surfaceHeight = 2;
                if (x >= width * 0.97 && z >= depth * 0.97)
                {
                    surfaceHeight = 13;
                }
                else if (x >= width * 0.95 && z >= depth * 0.95)
                {
                    surfaceHeight = 12;
                }
                else if (x >= width * 9 / 10 && z >= depth * 9 / 10)
                {
                    surfaceHeight = 11;
                }
                else if (x >= width * 7 / 8 && z >= depth * 7 / 8)
                {
                    surfaceHeight = 10;
                }
                else if (x >= width * 4 / 5 && z >= depth * 4 / 5)
                {
                    surfaceHeight = 9;
                }
                else if (x >= width * 3 / 4 && z >= depth * 3 / 4)
                {
                    surfaceHeight = 8;
                }
                else if (x >= width * 2 / 3 && z >= depth * 2 / 3)
                {
                    surfaceHeight = 7;
                }
                else if ((x >= width * 0.63 && x <= width * 0.65 && z >= 70) || (z >= depth * 0.63 && z <= depth * 0.65 && x >= 70))
                {
                    if (x < z)
                    {
                        switch (x)
                        {
                            case 63:
                                surfaceHeight = 4;
                                break;
                            case 64:
                                surfaceHeight = 5;
                                break;
                            case 65:
                                surfaceHeight = 6;
                                break;
                        }
                    } else
                    {
                        switch (z)
                        {
                            case 63:
                                surfaceHeight = 4;
                                break;
                            case 64:
                                surfaceHeight = 5;
                                break;
                            case 65:
                                surfaceHeight = 6;
                                break;
                        }
                    }
                    
                }

                for (int y = 0; y < height; y++)
                {
                    //parte per fare una collina
                    /*if (x > 9 && x < 27 && z > 13 && z < 25)
                    {
                        surfaceHeight = 5;
                    }
                    else
                    {
                        surfaceHeight = 2;
                    }*/


                    // classificazione in base all'altezza dei cubi
                    if (y == 0)
                    {
                        blocks[x, y, z] = BlockType.Stone;
                    }
                    else if (y == 1)
                    {
                        blocks[x, y, z] = BlockType.Dirt;
                    }
                    else if (y == 2)
                    {
                        blocks[x, y, z] = BlockType.Grass;
                    }
                    else if (y < surfaceHeight - 2)
                    {
                        blocks[x, y, z] = BlockType.Stone;
                    }
                    else if (y < surfaceHeight - 1)
                    {
                        blocks[x, y, z] = BlockType.Dirt;
                    }
                    else if (y == surfaceHeight - 1)
                    {
                        blocks[x, y, z] = BlockType.Grass;
                    }
                    else
                    {
                        blocks[x, y, z] = BlockType.Air;
                    }
                    // strada in mezzo al world
                    /*if ((x == width / 2 || x == width / 2 - 1) && y == 2)
                    {
                        blocks[x, y, z] = BlockType.Stone;
                    }
                    if ((z == depth / 2 || z == depth / 2 - 1) && y == 2)
                    {
                        blocks[x, y, z] = BlockType.Stone;
                    }*/

                }
            }
        }
        for (int x = width * 2 / 3; x < width - (width * 1 / 6); x++)
        {
            for (int z = depth * 2 / 3; z < depth - (depth * 1 / 6); z++)
            {
                for (int y = 0; y < height; y++)
                {
                    if((x >= width * 2 / 3 && x <= width * 2 / 3 + 3) && (z >= depth * 2 / 3 && z <= depth * 2 / 3 + 3) && (y >=3 && y < 6))
                    {
                        blocks[x, y, z] = BlockType.Air;
                    }
                    else if ((x > width * 2 / 3 && z > depth * 2 / 3) && (y >= 3 && y < 5))
                    {
                        blocks[x, y, z] = BlockType.Air;
                    }
                    if (y == 2)
                    {
                        blocks[x, y, z] = BlockType.Dirt;
                    } else if (y == 6 && blocks[x, y, z] != BlockType.Air)
                    {
                        blocks[x, y, z] = BlockType.Stone;
                    } else if (y == 7 && blocks[x, y, z] != BlockType.Air)
                    {
                        blocks[x, y, z] = BlockType.Dirt;
                    }
                }
            }
        }
        int indice = 0;

        for (int y = 2; y > 0; y--)
        {
            for (int x = width * 2 / 3; x < width - (width * 1 / 6); x++)
            {
                for (int z = depth * 2 / 3; z < depth - (depth * 1 / 6); z++)
                {
                    if (x >= width * 2 / 3 + indice || z >= depth * 2 / 3)
                    {
                        blocks[x, y, z] = BlockType.Air;
                    }
                }
            }
            indice++;
        }


        for (int y = 2; y < 9; y++)
        {
            for (int x = 0; x < width; x++)
            {
                for (int z = 0; z < depth; z++)
                {
                    if((z == 0 || x == 0 || z == depth - 1 || x == width - 1) && y < surfaceHeight + 7)
                        blocks[x, y, z] = BlockType.Stone;
                }
            }
        }
    }
    void CreateBlock(int x,int y,int z,BlockType type)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.AddComponent<Rigidbody>();
        block.GetComponent<Rigidbody>().isKinematic = true;
        block.GetComponent<Rigidbody>().useGravity = false;
        block.name = type + "_" + x + "_" + y + "_" + z;
        block.transform.localPosition = new Vector3(x,y,z);
        Renderer renderer = block.GetComponent<Renderer>();
        renderer.material.color = GetBlockColor(type);
    }
    void CreateHouse(int posx, int posz)
    {
        //prendo le posizioni della casa che rappresentano il centro della casa e creo una casa in quel punto
        // mura casa
        //Debug.Log("creo casa");
        surfaceHeight = 2;
        for (int y = surfaceHeight; y < surfaceHeight + 3; y++)
        {
            for (int x = posx - 3; x < posx + 2; x++)
            {
                for (int z = posz - 3; z < posz + 2; z++)
                {
                    if((z == posz - 3 || x == posx - 3 || z == posz + 1 || x == posx + 1) && y < surfaceHeight + 3)
                    {
                        blocks[x, y, z] = BlockType.Wall;
                        //Debug.Log("faccio mura in " + x + " ; " + y + " ; " + z);
                    }
                }
            }
        }
        //tetto
        int piano = 0;
        for (int y = surfaceHeight + 3; y < surfaceHeight + 6; y++)
        {
            for (int x = posx - 4 + piano; x < posx + 3 - piano; x++)
            {
                for (int z = posz - 4 + piano; z < posz + 3 - piano; z++)
                {
                    blocks[x, y, z] = BlockType.Roof;
                    //Debug.Log("faccio tetto in " + x + " ; " + y + " ; " + z);
                }
            }
            piano++;
        }
    }
    void RenderWorld()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < depth; z++)
                {
                    BlockType type = blocks[x, y, z];
                    if (type != BlockType.Air)
                    {
                        CreateBlock(x, y, z, type);
                    }
                }
            }
        }
    }
    
    Color GetBlockColor(BlockType type)
    {
        if (type == BlockType.Grass)
        {
            return Color.green;
        }
        else if (type == BlockType.Dirt)
        {
            return new Color(0.45f,0.25f,0.1f);
        }
        else if (type == BlockType.Stone)
        {
            return Color.gray;
        }
        else if (type == BlockType.Wall)
        {
            return Color.yellow;
        }
        else if (type == BlockType.Roof)
        {
            return Color.purple;
        }
        return Color.white;
    }
    bool IsInsideWorld(int x,int y,int z)
    {
        return
        x >= 0 &&
        x < width &&
        y >= 0 &&
        y < height &&
        z >= 0 &&
        z < depth;
    }
    public BlockType GetBlock(int x,int y,int z)
    {
        if (IsInsideWorld(x, y, z))
        {
            return blocks[x, y, z];
        }
        return BlockType.Air;
    }
}