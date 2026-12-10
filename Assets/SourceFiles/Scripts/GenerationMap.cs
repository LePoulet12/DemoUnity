using UnityEngine;

public class GenerationMap : MonoBehaviour
{
    public NewBehaviourScript[] vitresGauche;
    public NewBehaviourScript[] vitresDroite;

    private int[,] maps =
    {
        // Map 1
        { 0, 1, 0, 0, 1, 0, 1, 0, 0, 1 },

        // Map 2
        { 1, 0, 1, 0, 0, 1, 0, 1, 0, 0 },

        // Map 3
        { 0, 0, 1, 1, 0, 0, 1, 1, 0, 1 }
    };

    void Start()
    {
        GenererMap();
    }

    public void GenererMap()
    {
        int map = Random.Range(0, maps.GetLength(0));

        for (int i = 0; i < 10; i++)
        {
            vitresGauche[i].ConfigurerVitre(maps[map, i] == 0);
            vitresDroite[i].ConfigurerVitre(maps[map, i] == 1);
        }
    }
}