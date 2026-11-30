using UnityEngine;

public class CreateHouse : MonoBehaviour
{

    public void Start()
    {
        int misure = 5;
        BuildFloor(7, 7);
        BuildWall(1, 1, misure, 3, true);
        BuildWall(misure, 1, misure, 3, false);
        BuildWall(1, misure, misure, 3, true);
        BuildWall(1, 1, misure, 3, false);
        BuildRoof(1, 1, 3, misure);
    }
    void CreateBlock(float x, float y, float z)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.transform.position = new Vector3(x, y, z);
    }

    void BuildFloor(int x, int y)
    {
        for (int i = 0; i < x; i++)
        {
            for (int j = 0; j < y; j++)
            {
                //CreateBlock(i - x / 2, 0, j - y / 2);
                CreateBlock(i, 0, j);
            }
        }
    }
    void BuildWall(int posx, int posz, int lato, int altezza, bool orizzontale)
    {
        for (int i = 0; i < lato; i++)
        {
            for (int j = 0; j < altezza; j++)
            {
                if (orizzontale)
                    CreateBlock(i + posx, j, posz);
                else
                    CreateBlock(posx, j, i + posz);
            }
        }
    }
    void BuildRoof(int posx, int posz, int posy, int altezza)

    {
        for(int k = altezza; k > 0; k -= 2)
        {
            for (int i = 0; i < k; i++)
            {
                for (int j = 0; j < k; j++)
                {
                    CreateBlock(i + posx, posy, j + posz);
                }
            }
            posx++;
            posz++;
            posy++;
        }
    }
}
