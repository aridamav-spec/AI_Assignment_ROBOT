using System.Collections.Generic;
using System.IO;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    float distance = 0;
    GameObject playerPos;
    EnemyController controller;
    float repathTick = 1f; // Hur ofta den ändrar sin path
    float repathTimer = 0;
    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        controller.InitializeController();
    }
    EnemyStates state = EnemyStates.Idle;
    public enum EnemyStates
    {
        Idle,
        MoveToPlayer,
        ShootPlayer
    }
    private void Update()
    {
        // This is required to update the controller that moves the enemy and makes it shoot.
        controller.UpdateController();

        if (playerPos == null)
        {
            playerPos = GameObject.FindGameObjectWithTag("Player");
            distance = Vector3.Distance(transform.position, playerPos.transform.position);
        }

        //MoveNorth();
        switch (state)
        {
            case EnemyStates.Idle:
                FindPlayer();
                if (playerPos != null)
                {
                    state = EnemyStates.MoveToPlayer;
                }
                break;
            case EnemyStates.MoveToPlayer:
                MoveToPlayer();
                if (distance < 10)
                {
                    state = EnemyStates.ShootPlayer;
                }
                break;
            case EnemyStates.ShootPlayer:
                ShootPlayer();
                if (distance > 10)
                {
                    state = EnemyStates.MoveToPlayer;
                }
                break;
        }
    }
    // hitta spelare
    public void FindPlayer()
    {
        playerPos = GameObject.FindGameObjectWithTag("Player");
    }
    // gå till spelare
    public void MoveToPlayer()
    {
        if (playerPos == null)
        {
            return;
        }

        repathTick -= Time.deltaTime;
        if (repathTick <= 0)
        {
            repathTick = 1f;
            List<Vector2Int> path = GetPath(playerPos.transform.position);
            if (path.Count > 0)
            {
                controller.SetMoveBuffer(path);
            }
        }
    }
    // skjuta spelare (WIP)
    public void ShootPlayer()
    {
        if (playerPos != null)
        {
            if (distance < 10)
            {
                controller.AddShootBuffer(playerPos.transform.position);
            }
            else
            {
                state = EnemyStates.MoveToPlayer;
            }
        }
    }

    public void MoveNorth() // The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        if (controller.CanStep(myCurrent, moveForward)) controller.AppendMoveBuffer(moveForward);
    }

    public List<Vector2Int> GetPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new List<Vector2Int>();

        // In the beginning for your djikstra you might want a start and goal position in gridspace!
        // GetPosition will return a world pos converted to gridspace
        // (it will always return the closest tile to the position you gave)

        Vector2Int start = controller.GetPosition(transform.position);


        Vector2Int goal = controller.GetPosition(aGoal);


        // you can check if a point is even walkable
        if (!controller.IsWalkable(start) || !controller.IsWalkable(goal))
        {
            return path;
        }
        if (start == goal)
        {
            return path;
        }
        // kollar kortaste väg mellan "start" och "goal"
        Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        frontier.Enqueue(start);
        cameFrom[start] = start;

        bool foundGoal = false;

        while (frontier.Count > 0)
        {
            //dequeues the current frontier since it is now "visited" and changes the current to the dequeued grid
            Vector2Int current = frontier.Dequeue();
            if (current == goal)
            {
                foundGoal = true;
                break;
            }
            //Then checks the neighbors of the new current except the "visited" ones
            List<Vector2Int> neighbors = controller.GetNeighbors(current);
            foreach (Vector2Int next in neighbors)
            {
                if (!cameFrom.ContainsKey(next) && controller.CanStep(current, next))
                {
                    frontier.Enqueue(next);
                    cameFrom[next] = current;
                }
            }
            //the neighbors (The frontier) of the start is parented to start
            //when the neighbors are visited they are removed from the frontier and added to the "cameFrom" aka the visited 
            //the neighbors of the new current are parented to the new visited current

        }
        if (foundGoal)
        {
            Vector2Int current = goal;
            while (current != start)
            {
                path.Add(current);
                current = cameFrom[current];
            }
            path.Reverse();

            return path;
        }

        // you can get the 8 neighbors of a tile
        /*      List<Vector2Int> neighbors = controller.GetNeighbors(start);

              // This current acts as a marker for where i currently am in the algorithm
              Vector2Int current = start;

              for (int i = 0; i < neighbors.Count; i++)
              {
                  // can step will see if you can actually walk to this tile FROM x to y
                  // if the tile you want to walk to is too far away it won't work
                  // CanStep will also do a IsWalkable check for you.
                  if (controller.CanStep(current, neighbors[i]))
                  {
                      current = neighbors[i];
                      path.Add(current);
                  }
              }

              // The following code is just filling the path with more tiles going positive in x.
              // if at any point i reach a tile that i can't step on, i break the for loop.
              for (int i = 0; i < 100; i++)
              {
                  if (controller.CanStep(current, current + new Vector2Int(1, 0)))
                  {
                      current = current + new Vector2Int(1, 0);
                      path.Add(current);
                  }
                  else
                  {
                      break;
                  }
              } */

        // You can also try to shoot at a position! like the player >:)
        // Adding multiple at the same time means that the enemy will
        // stop moving and shoot until it's shoot buffer is empty

        // Remember! The shoot buffer is not part of the grid positions,
        // It only lives in world position.
        /*     controller.AddShootBuffer(transform.position + new Vector3(10, 0, 0));
             controller.AddShootBuffer(transform.position + new Vector3(-10, 0, 0));
             controller.AddShootBuffer(transform.position + new Vector3(0, 0, 10));
             controller.AddShootBuffer(transform.position + new Vector3(0, 0, -10)); */

        return path;
    }
}
