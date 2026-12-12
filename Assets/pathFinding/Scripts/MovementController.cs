using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace CustomPathfinding
{
    public class MovementController : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 5f;
        public float turnSpeed = 360f;
        public float stopDistance = 0.1f;

        private List<Node> currentPath;
        private int targetIndex;
        private Coroutine moveCoroutine;

      
        public void SetPath(List<Node> newPath)
        {
            if (newPath == null || newPath.Count == 0) return;

            
            currentPath = newPath;
            targetIndex = 0;

            if (moveCoroutine == null)
            {
                moveCoroutine = StartCoroutine(FollowPathRoutine());
            }
        }

        private IEnumerator FollowPathRoutine()
        {
            while (true)
            {
                
                if (currentPath == null || targetIndex >= currentPath.Count)
                {
                    moveCoroutine = null;
                    yield break; 
                }

                Vector3 currentWaypoint = currentPath[targetIndex].worldPosition;
                currentWaypoint.y = transform.position.y;

               
                if (Vector3.Distance(transform.position, currentWaypoint) <= stopDistance)
                {
                    targetIndex++;
                    continue;
                }

                Vector3 direction = (currentWaypoint - transform.position).normalized;
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
                }

                transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime, Space.Self);

                yield return null;
            }
        }
        private void OnDrawGizmos()
        {
            if (currentPath != null && currentPath.Count > 0)
            {
                Gizmos.color = Color.green; 

                for (int i = targetIndex; i < currentPath.Count; i++)
                {
                    Gizmos.DrawCube(currentPath[i].worldPosition, Vector3.one * 0.2f);

                    if (i == targetIndex)
                    {
                        Gizmos.DrawLine(transform.position, currentPath[i].worldPosition);
                    }
                    else
                    {
                        Gizmos.DrawLine(currentPath[i - 1].worldPosition, currentPath[i].worldPosition);
                    }
                }
            }
        }
    }
}