using UnityEngine;
using System.Collections.Generic;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CustomPathfinding
{
    public class MouseController : MonoBehaviour
    {
        [Header("Selection & Units")]
        public List<PlayerCommandBrain> selectedAgents = new List<PlayerCommandBrain>();
        public LayerMask groundLayer;
        public LayerMask agentLayer;
        public LayerMask enemyLayer;
        public LayerMask itemLayer;
        public LayerMask buildingLayer;

        [Header("UI Selection Box")]
        public RectTransform selectionBoxUI;
        public Canvas parentCanvas;

        private Vector2 startMousePosition;
        private bool isDragging = false;
        public SetInfoScript InfoScript;

        private void Update()
        {
            bool isSelectDown = false;
            bool isSelectUp = false;
            bool isSelectHeld = false;
            bool isMoveCommand = false;
            Vector2 mousePos = Vector2.zero;
            bool isMultiSelectHeld = false;

#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null && !GameManager.Instance.isUIInteracting)
            {
                mousePos = Mouse.current.position.ReadValue();

                isSelectDown = Mouse.current.leftButton.wasPressedThisFrame;
                isSelectUp = Mouse.current.leftButton.wasReleasedThisFrame;
                isSelectHeld = Mouse.current.leftButton.isPressed;

                isMoveCommand = Mouse.current.rightButton.wasPressedThisFrame;

                isMultiSelectHeld = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
            }
#else
            if(!GameManager.Instance.isUIInteracting)
            {

            mousePos = Input.mousePosition;
            
            isSelectDown = Input.GetMouseButtonDown(0);
            isSelectUp = Input.GetMouseButtonUp(0);
            isSelectHeld = Input.GetMouseButton(0);
            
            isMoveCommand = Input.GetMouseButtonDown(1);
            
            isMultiSelectHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            }
#endif



            if (isSelectDown)
            {
                startMousePosition = mousePos;
                isDragging = true;

                if (selectionBoxUI != null)
                {
                    selectionBoxUI.gameObject.SetActive(true);
                    selectionBoxUI.sizeDelta = Vector2.zero;
                }
            }

            if (isDragging && isSelectHeld && selectionBoxUI != null)
            {
                UpdateSelectionBoxUI(mousePos);
            }

            if (isSelectUp && isDragging)
            {
                isDragging = false;
                if (selectionBoxUI != null)
                {
                    selectionBoxUI.gameObject.SetActive(false);
                }

                if (Vector2.Distance(startMousePosition, mousePos) < 10f)
                {
                    HandleSingleSelection(mousePos, isMultiSelectHeld);
                }
                else 
                {
                    HandleBoxSelection(mousePos, isMultiSelectHeld);
                }
            }

            if (isMoveCommand && selectedAgents.Count > 0)
            {
                Ray ray = Camera.main.ScreenPointToRay(mousePos);
               
                if (Physics.Raycast(ray, out RaycastHit hit, 100f, itemLayer))
                {
                    foreach (PlayerCommandBrain agent in selectedAgents)
                    {
                        HumanController humanController=agent.gameObject.GetComponent<HumanController>();
                        agent.MoveToLocation(hit.point);
                        humanController.target = hit.collider.gameObject;
                        humanController.working=false;
                        humanController.SetWork(HumanController.Work.Gathering);
                    }
                   
                }               
                else if(Physics.Raycast(ray, out  hit, 100f, buildingLayer))
                {
                     
                    if(hit.collider.CompareTag("Storage"))
                    {
                        foreach (PlayerCommandBrain agent in selectedAgents)
                        {
                            HumanController humanController=agent.gameObject.GetComponent<HumanController>();
                            humanController.working=false;
                            humanController.target = hit.collider.gameObject;
                            agent.MoveToLocation(hit.collider.transform.position);
                            humanController.SetWork(HumanController.Work.Going);
                            StartCoroutine(humanController.ClearingInv(hit.collider.gameObject));
                           


                        }
                    }
                     else if(hit.collider.CompareTag("House"))
                    {
                        foreach (PlayerCommandBrain agent in selectedAgents)
                        {
                            HumanController humanController=agent.gameObject.GetComponent<HumanController>();
                            humanController.target = hit.collider.gameObject;
                            agent.MoveToLocation(hit.collider.transform.position);
                            humanController.SetWork(HumanController.Work.Going);
                            StartCoroutine(humanController.GoToSleep(hit.collider.transform));
                            humanController.working=false;
  
                            Debug.Log("campfire");                         
                        }
                    }                   
                    else
                    {
                        foreach (PlayerCommandBrain agent in selectedAgents)
                        {
                            HumanController humanController=agent.gameObject.GetComponent<HumanController>();
                            humanController.working=false;
                            humanController.target = hit.collider.gameObject;
                            agent.MoveToLocation(hit.collider.transform.position);
                            humanController.SetWork(HumanController.Work.Going);


                        }
                    }
                     
                }
                  else if (Physics.Raycast(ray, out  hit, 100f, enemyLayer))
                {
                    foreach (PlayerCommandBrain agent in selectedAgents)
                    {
                        HumanController humanController=agent.gameObject.GetComponent<HumanController>();
                        agent.MoveToLocation(hit.point);
                        humanController.activeWork = HumanController.Work.Attack;
                        humanController.target = hit.collider.gameObject;
                        agent.StartCoroutine(humanController.Attack(hit.collider.gameObject));
                    }
                    

                }

                else if (Physics.Raycast(ray, out  hit, 100f, groundLayer))
                {
                    foreach (PlayerCommandBrain agent in selectedAgents)
                    {
                        agent.MoveToLocation(hit.point);
                        Debug.Log("asfkaskdfjba");
                        agent.gameObject.GetComponent<HumanController>().activeWork = HumanController.Work.Going;
                        agent.gameObject.GetComponent<HumanController>().target = hit.collider.gameObject;
                      
                    }
                    

                }

            }
        }
        public GameObject FindClosestObj(string tag1,float SerchDistance,LayerMask layer)
    {
        
        Collider[] Items = Physics.OverlapSphere(transform.position, SerchDistance, layer);

        // Eğer etrafta hiç eşya yoksa null döndür
        if (Items.Length == 0)
        {
            return null; 
        }

        GameObject ClosestObj = null;
        float shortestDistance = Mathf.Infinity;
        Vector3 pos = transform.position;

        foreach (Collider esyaCollider in Items)
        {
            GameObject item = esyaCollider.gameObject; 

            
            if (!item.CompareTag(tag1)) continue;

            float Distance = Vector3.Distance(item.transform.position, pos);

            if (Distance < shortestDistance)
            {
                shortestDistance = Distance;
                ClosestObj = item;
            }
        }

        return ClosestObj;
        
    }
        private void UpdateSelectionBoxUI(Vector2 currentMousePos)
        {
            if (parentCanvas == null) return;

            RectTransform canvasRect = parentCanvas.transform as RectTransform;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                startMousePosition,
                parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : Camera.main,
                out Vector2 localStart);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                currentMousePos,
                parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : Camera.main,
                out Vector2 localEnd);

            float width = Mathf.Abs(localEnd.x - localStart.x);
            float height = Mathf.Abs(localEnd.y - localStart.y);

            Vector2 boxCenter = (localStart + localEnd) / 2f;

            selectionBoxUI.anchoredPosition = boxCenter;
            selectionBoxUI.sizeDelta = new Vector2(width, height);
        }

        private void HandleSingleSelection(Vector2 mousePos, bool multiSelect)
        {
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, agentLayer))
            {
                PlayerCommandBrain clickedAgent = hit.collider.GetComponent<PlayerCommandBrain>();
               
                if (clickedAgent != null)
                {
                    if (!multiSelect) ClearSelection();
                    if (!selectedAgents.Contains(clickedAgent)) selectedAgents.Add(clickedAgent);
                    InfoScript.ListStat();
                }
                
            }
            else
            {
                if (!multiSelect) ClearSelection();
                InfoScript.ClosePanel();
            }
        }

        private void HandleBoxSelection(Vector2 endMousePos, bool multiSelect)
        {
            if (!multiSelect) ClearSelection();

            Vector2 min = Vector2.Min(startMousePosition, endMousePos);
            Vector2 max = Vector2.Max(startMousePosition, endMousePos);

            Rect selectionRect = new Rect(min.x, min.y, max.x - min.x, max.y - min.y);

            PlayerCommandBrain[] allAgents = FindObjectsByType<PlayerCommandBrain>(FindObjectsSortMode.None);

            foreach (PlayerCommandBrain agent in allAgents)
            {
                Vector3 screenPos = Camera.main.WorldToScreenPoint(agent.transform.position);

                if (screenPos.z > 0 && selectionRect.Contains(screenPos))
                {
                    if (!selectedAgents.Contains(agent))
                    {
                        selectedAgents.Add(agent);
                    }
                }
            }
            InfoScript.ListStat();
        }

        private void ClearSelection()
        {
            selectedAgents.Clear();
            InfoScript.ClosePanel();
        }
    }
}