using UnityEngine;
using System;

public class WorldBuilder : MonoBehaviour 
{
    private System.Random rand = new System.Random();

    public TrapdoorController[] trapdoors = new TrapdoorController[5];
    public void BuildWorld()
    {
        BuildFloor(10, 10);
        BuildTower(1, 1, 4);
        BuildTower(8, 1, 4);
        BuildTower(1, 8, 4);
        BuildTower(8, 8, 4);
        BuildWall(1, 5, 8, 3);
    }
    public void Pavimento()
    {
        MoveTrapdoor();
        BuildFloor(10, 10);
    }
    void MoveTrapdoor()
    {
        for (int k = 0; k < trapdoors.Length; k++)
        {
            int i = 0;
            trapdoors[k].transform.position = new Vector3(rand.Next(10), 0, (float)(rand.Next(10) - 0.5));
            bool diverso = false;
            while (!diverso && i < trapdoors.Length)
            {
                if (i != k)
                {
                    if (trapdoors[k].transform.position != trapdoors[i].transform.position)
                    {
                        diverso = true;
                        i++;
                    }
                    else
                    {
                        trapdoors[k].transform.position = new Vector3(rand.Next(10), 0, (float)(rand.Next(10) - 0.5));
                        diverso = false;
                        i = 0;
                    }
                }
                else
                    i++;
            }
        }
        
        Debug.Log($"ho spostato la trappola: {gameObject.name}");
    }
    void CreateBlock(float x, float y, float z)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.AddComponent<Rigidbody>();
        block.GetComponent<Rigidbody>().isKinematic = true;
        block.GetComponent<Rigidbody>().useGravity = false;
        block.transform.position = new Vector3(x, y, z);
    }

    void BuildFloor(int x, int y)
    {
        bool trappola = false;
        for (int i = 0; i < x; i++)
        {
            for (int j = 0; j < y; j++)
            {
                //i == trapdoorx && j == trapdoory
                for (int k = 0; k < trapdoors.Length; k++)
                {
                    int trappolaAttualeX = (int)(trapdoors[k].transform.position.x + 0.5);
                    int trappolaAttualeZ = (int)(trapdoors[k].transform.position.z + 0.5);
                    if (i ==  trappolaAttualeX && j == trappolaAttualeZ)
                    {
                        //Debug.Log(trappolaAttualeZ, "   ", trappolaAttualeX);
                        trappola = true;
                    }
                }
                if (trappola)
                {
                    Debug.Log("Qui va la botola");
                    trappola = false;
                }
                else
                {
                    //CreateBlock(i - x / 2, 0, j - y / 2);
                    CreateBlock(i, -0.5f, j);
                }
            }
        }
    }

    void BuildWall(int posx, int posz, int larghezza, int altezza)
    {
        for (int i = 0; i < larghezza; i++)
        {
            for (int j = 0; j < altezza; j++)
            {
                CreateBlock(i + posx, j, posz); 
            }
        }
    }
    void BuildTower(int posx, int posz, int altezza)
    {
        for (int i = 0; i < altezza; i++)
        {
            CreateBlock(posx, i, posz);
        }
    }
}
