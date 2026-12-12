using System;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Building : MonoBehaviour
{
    public GameManager gm;
    public GameObject[] Buildings;
    public GameObject newBuilding;
    public bool isBuilding, isTouching;
    public Camera cam;
    public LayerMask CollisionLayer, BuildingLayer;
    public Vector3 size;
    Color c;
    Material m;
    public CardSelectScript card;
    void Start()
    {

    }

    Vector3 GetMouseWorldPosition()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000, BuildingLayer))
        {
            Vector3 newPos = hit.point * 10;
            newPos.x = Mathf.Round(newPos.x);
            newPos.z = Mathf.Round(newPos.z);
            newPos /= 10;
            Vector3 pos = newPos;
            pos.y += .5f;

            return pos;
        }

        return Vector3.zero;
    }


    // Update is called once per frame
    void Update()
    {


        if (isBuilding)
        {
            newBuilding.transform.position = GetMouseWorldPosition();
            Collider[] hits = Physics.OverlapBox(
            newBuilding.transform.position,
            size,
            gameObject.transform.rotation, CollisionLayer);

            if (hits.Length == 0)
            {
                isTouching = false;
                newBuilding.GetComponent<Renderer>().material.color = c;


            }
            else
            {
                isTouching = true;
                newBuilding.GetComponent<Renderer>().material.color = Color.red;
            }           
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                Destroy(newBuilding);
                card.BuildingCancel();
                isBuilding = false;
                newBuilding = null;
                canBuild = true;

            }
            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                Build2();
            }

        }
    }
    public void Build2()
    {
        canBuild = true;
        Debug.Log("111");
        if (!isTouching)
        {
            
            newBuilding.layer = LayerMask.NameToLayer("Building");
            isBuilding = false;
            newBuilding = null;
        }
        else
        {
            Destroy(newBuilding);
            card.BuildingCancel();
            isBuilding = false;
            newBuilding = null;
        }
        
    }


    public bool canBuild = true;
    public void Build(int id)
    {
       


        if (canBuild)
        {
            newBuilding = Instantiate(Buildings[id], new Vector3(0, 0, 0), quaternion.identity);
            isBuilding = true;
            m = newBuilding.GetComponent<Renderer>().material;
            c = newBuilding.GetComponent<Renderer>().material.color;
            canBuild = false;
        }

    }
}
