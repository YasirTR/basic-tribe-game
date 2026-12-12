using UnityEngine;
using System.Collections.Generic;

namespace CustomPathfinding
{
    [RequireComponent(typeof(MovementController))]
    public class ChaserBrain : MonoBehaviour
    {
        [Header("Target & AI Settings")]
        public Transform target;    
        public float pathUpdateDelay = 0.2f; 

        private Pathfinding pathfinding;
        private MovementController legs;
        private float pathUpdateTimer;

        private void Awake()
        {
            pathfinding = FindFirstObjectByType<Pathfinding>();
            legs = GetComponent<MovementController>();
        }

        private void Update()
        {
            if (target == null) return;

            pathUpdateTimer += Time.deltaTime;
            
            if (pathUpdateTimer >= pathUpdateDelay)
            {
                UpdatePath();
                pathUpdateTimer = 0f;
            }
        }

        private void UpdatePath()
        {
           
            List<Node> newPath = pathfinding.FindPath(transform.position, target.position);

           
            if (newPath != null && newPath.Count > 0)
            {
                legs.SetPath(newPath);
            }
        }
    }
}