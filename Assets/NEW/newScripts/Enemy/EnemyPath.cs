using UnityEngine;
using System.Collections.Generic;

public class EnemyPath : MonoBehaviour
{
    [Header("Waypoint List")]
    // List of waypoints used by enemy for patrolling
    public List<Transform> waypoints = new List<Transform>();

    void Start()
    {
        // No initialization needed for now
    }

    
}