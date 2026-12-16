using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireStarter : MonoBehaviour
{
    [SerializeField] GameObject prefab_Fire;

    List<Vector2Int> directions = new()
    {
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(0, -1)
    };

    public Vector2Int GetPosition(Vector3 world)
    {
        Vector2Int returnValue = Vector2Int.zero;
        float minDist = float.MaxValue;
        foreach (var t in MapGrid.Instance.GetTiles())
        {
            float curDist = Vector3.Distance(world, t.Value.tile_object.transform.position);
            if (curDist < minDist)
            {
                returnValue = t.Key;
                minDist = curDist;
            }
        }
        return returnValue;
    }

    private void Start()
    {
        StartCoroutine(FireTick());
    }


    List<Vector2Int> VisitedFireNodes = new(); // aka our visited nodes
    Queue<Vector2Int> UnvisitedFireNodes = new(); // aka our unvisited nodes
    IEnumerator FireTick()
    {
        // BFS
        // To kick start BFS, add a first position where floodfills from!
        UnvisitedFireNodes.Enqueue(GetPosition(transform.position));

        while (UnvisitedFireNodes.Count > 0)
        {
            Vector2Int current = UnvisitedFireNodes.Dequeue();

            foreach (Vector2Int neighborDirection in directions)
            {
                // have we NOT already visited this neighbor? is it a VALID tile?
                if (VisitedFireNodes.Contains(current + neighborDirection) == false &&
                    MapGrid.Instance.GetTiles().ContainsKey(current + neighborDirection))
                {
                    // messy way to convert grid position to world postion ->
                    // MapGrid.Instance.GetTiles()[ GridPosition ].tile_object.transform.position

                    GameObject fire = Instantiate(prefab_Fire,
                        MapGrid.Instance.GetTiles()[current + neighborDirection].tile_object.transform.position,
                        Quaternion.identity);

                    Destroy(fire, Random.Range(4, 6));

                    // we have now visited the node, add it to 
                    VisitedFireNodes.Add(current + neighborDirection);

                    // add it to unvisited so that we can access it's NEIGHBORS
                    UnvisitedFireNodes.Enqueue(current + neighborDirection);

                    yield return new WaitForSeconds(0.07f / UnvisitedFireNodes.Count);
                }
            }
        }
    }
}
