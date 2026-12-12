using UnityEngine;
using System.Collections.Generic;

namespace CustomPathfinding
{
    [RequireComponent(typeof(MovementController))]
    public class PlayerCommandBrain : MonoBehaviour
    {
        private Pathfinding pathfinding;
        public MovementController legs;
        public HumanController Self;

        private void Awake()
        {
            Self = GetComponent<HumanController>();
            pathfinding = FindFirstObjectByType<Pathfinding>();
            legs = GetComponent<MovementController>();
        }

        public void MoveToLocation(Vector3 targetPosition)
        {
            if (pathfinding == null || legs == null) return;

            List<Node> newPath = pathfinding.FindPath(transform.position, targetPosition);

            if (newPath != null && newPath.Count > 0)
            {
                legs.SetPath(newPath);
            }
        }
    }
}