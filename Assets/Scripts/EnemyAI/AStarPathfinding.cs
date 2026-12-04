
using UnityEngine;
using System.Collections.Generic;

public class AStarPathfinding : MonoBehaviour
{
    public GameObject ground;
    public float cellSize = 0.5f;
    public float characterRadius = 0.5f;

    private bool[,] blocked;
    private int width;
    private int height;
    private Vector3 origin;
    private float gridY;

    // Creates the grid and checks which cells have Mansion floor
    void CreateGrid()
    {
        Bounds bounds = ground.GetComponent<Collider>().bounds;

        origin = bounds.min;
        gridY = bounds.max.y;

        width = Mathf.FloorToInt(bounds.size.x / cellSize);
        height = Mathf.FloorToInt(bounds.size.z / cellSize);

        blocked = new bool[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 point =
                    GridToWorld(new Vector2Int(x, z));

                // checks every object underneath this grid cell
                RaycastHit[] floorHits = Physics.RaycastAll(
                    point + Vector3.up * 10f,
                    Vector3.down,
                    30f,
                    Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore
                );

                bool hasMansionFloor = false;

                foreach (RaycastHit hit in floorHits)
                {
                if (hit.collider.CompareTag("Wall"))
                {
                    hasMansionFloor = true;
                    break;
                }
            }

            // cells without Mansion floor cannot be used
            blocked[x, z] = !hasMansionFloor;
        }
    }
}

    // Converts a position into a grid cell
    Vector2Int WorldToGrid(Vector3 position)
    {
        int x = Mathf.FloorToInt(
            (position.x - origin.x) / cellSize);

        int z = Mathf.FloorToInt(
            (position.z - origin.z) / cellSize);

        return new Vector2Int(
            Mathf.Clamp(x, 0, width - 1),
            Mathf.Clamp(z, 0, height - 1)
        );
    }

    // Converts a grid cell back into a world position
    Vector3 GridToWorld(Vector2Int cell)
    {
        return new Vector3(
            origin.x + (cell.x + 0.5f) * cellSize,
            gridY,
            origin.z + (cell.y + 0.5f) * cellSize
        );
    }

    // The Manhattan distance heuristic
    int Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) +
               Mathf.Abs(a.y - b.y);
    }

    public List<Vector3> FindPath(
        Vector3 startPosition, Vector3 goalPosition)
    {
        CreateGrid();

        Vector2Int start = WorldToGrid(startPosition);
        Vector2Int goal = WorldToGrid(goalPosition);

        if (blocked[goal.x, goal.y] ||
            blocked[start.x, start.y])
        {
            return new List<Vector3>();
        }

        List<Vector2Int> open = new List<Vector2Int>();
        HashSet<Vector2Int> closed = new HashSet<Vector2Int>();

        Dictionary<Vector2Int, Vector2Int> parent =
            new Dictionary<Vector2Int, Vector2Int>();

        Dictionary<Vector2Int, int> gCost =
            new Dictionary<Vector2Int, int>();

        open.Add(start);
        gCost[start] = 0;

        Vector2Int[] directions =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };

        while (open.Count > 0)
        {
            Vector2Int current = open[0];

            // Selects the cell with the lowest F cost
            foreach (Vector2Int cell in open)
            {
                int f = gCost[cell] + Heuristic(cell, goal);
                int currentF = gCost[current] +
                               Heuristic(current, goal);

                if (f < currentF)
                    current = cell;
            }

            // Reconstructs the path when the goal is found
            if (current == goal)
            {
                List<Vector3> path = new List<Vector3>();

                while (current != start)
                {
                    Vector3 point = GridToWorld(current);
                    point.y = startPosition.y;

                    path.Add(point);
                    current = parent[current];
                }

                path.Reverse();

                if (path.Count == 0)
                {
                    Vector3 point = GridToWorld(goal);
                    point.y = startPosition.y;
                    path.Add(point);
                }

                return path;
            }

            open.Remove(current);
            closed.Add(current);

            foreach (Vector2Int direction in directions)
            {
                Vector2Int neighbor = current + direction;

                // Ignores cells outside the grid
                if (neighbor.x < 0 || neighbor.x >= width ||
                    neighbor.y < 0 || neighbor.y >= height)
                    continue;

                // Ignores obstacles and visited cells
                if (blocked[neighbor.x, neighbor.y] ||
                    closed.Contains(neighbor))
                    continue;

                int newCost = gCost[current] + 1;

                if (!gCost.ContainsKey(neighbor) ||
                    newCost < gCost[neighbor])
                {
                    gCost[neighbor] = newCost;
                    parent[neighbor] = current;

                    if (!open.Contains(neighbor))
                        open.Add(neighbor);
                }
            }
        }
        return new List<Vector3>();
    }
}
