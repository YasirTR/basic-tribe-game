using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CardSelectScript : MonoBehaviour
{
    public GameObject parent;
    public GridLayoutGroup gl;
    public int order,count;
    public Vector3 size, bigSize;
    public Vector3 posDif;
    bool isDragging;
    public LayerMask Layer;
    public CardScript card;
    public bool isCraft;
    
    void Start()
    {
       
        if (count > 1)
        {
            card.Count.text = "x" + count;

        }
        else
        {
            card.Count.text="";
        }
    }
    void Awake()
    {

        if (!isCraft)
        {
            parent = GameObject.FindGameObjectWithTag("Hand");

        }
        else
        {
            parent = GameObject.FindGameObjectWithTag("Hand");

        }
        gl = parent.GetComponent<GridLayoutGroup>();
        
    }
    public void OnMouseEnter()
    {
        GameManager.Instance.isUIInteracting = true;
        gl.enabled = false;

        if (!isCraft)
        {
            order = transform.GetSiblingIndex();
            gameObject.transform.SetAsLastSibling();

        }

        transform.localScale = bigSize;
        transform.localPosition += posDif;
        Update2();
    }
    public void Update2()
    {
        if (count > 1)
        {
            card.Count.text = "x" + count;

        }
        else
        {
            card.Count.text="";
        }
    }
    public void OnMouseExit()
    {
        GameManager.Instance.isUIInteracting = false;
        if(!isCraft)
        {
            transform.SetSiblingIndex(order);

        }

        transform.localScale = size;
        transform.localPosition -= posDif;
        transform.localPosition = new Vector3(transform.
        localPosition.x, transform.localPosition.y, 0);
        
        gl.enabled = false;
        gl.enabled = true;
        Update2();

    }

    public void OnDragging()
    {
        if (card.info.Type == "Building" && string.IsNullOrEmpty(card.info.Type2))
        {
            OnMouseExit();
            return;
        }
        if (!isCraft)
        {
            if (card.info.Type == "Building")
            {
                GameManager.Instance.building.Build(int.Parse(card.info.Type2));
                GameManager.Instance.building.card = this;
                card.SetTransparant();
            }
            Vector2 mousePos = Mouse.current.position.ReadValue();
            transform.position = mousePos;
        }

    }
    bool cancel;
    public void BuildingCancel()
    {
        cancel = true;
        OnMouseExit();
        card.setColor();
        count++;
    }
    public void onMouseButtonUp()
    {
        if (card.info.Type == "Building" && string.IsNullOrEmpty(card.info.Type2))
        {
            OnMouseExit();
            return;
        }
        if (card.info.Type == "Building")
        {
            if (!cancel)
            {
                GameManager.Instance.building.Build2();

                if (count > 2)
                {

                    count--;
                    OnMouseExit();
                    card.setColor();
                }
                else 
                {
                    Destroy(gameObject);
                }
                
            }
            else
            {
                OnMouseExit();
                card.setColor();
            }


            cancel = false;
        }
        else
        {
            Vector3 pos = GetMouseWorldPosition();
        if (pos.y == 0)
        {
            OnMouseExit();
        }
        }
        
      
    }
    public void OnMouseClick()
    {
        if (isCraft)
        {
            transform.GetComponentInParent<CraftScript>().removeCard(card.info.name);
            if (GameManager.Instance.AddCardBool(card.info.name))
            {
                if (count <= 1)
                {
                    Destroy(gameObject);

                }
                else
                {
                    count--;
                }

            }
            else
            {
                if (count <= 1)
                {
                    transform.SetParent(parent.transform);
                    isCraft = false;
                    size = new Vector3(1.7f, 1.7f, 1.7f);
                    bigSize = new Vector3(3, 3, 3);
                    posDif = new Vector3(0, 50, 0);
                }
                else
                {
                    count--;
                    GameManager.Instance.CreateCard(card.info.name);
                }

            }

            OnMouseExit();

        }


    }
   
    Vector3 GetMouseWorldPosition()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000, Layer))
        {
            Vector3 newPos = hit.point * 10;
            newPos.x = Mathf.Round(newPos.x);
            newPos.z = Mathf.Round(newPos.z);
            newPos /= 10;
            Vector3 pos = newPos;
            pos.y += .5f;

            if (hit.collider.CompareTag("Agent"))
            {

                if (card.info.Type == "Equipt")
                {
                    HumanController humanController = hit.collider.GetComponent<HumanController>();
                    int a = humanController.ChechForEquipmentSlot();
                    if(a>=0)
                    {
                        humanController.equipment[a].amount = 1;
                        humanController.equipment[a].itemName = card.info.Name;
                        humanController.equipment[a].type = card.info.Type2 ;
                        humanController.equipment[a].kind = "Equipt";
                        Destroy(gameObject);
                        Update2();
                    }
                }
                else
                {
                    OnMouseExit();
                }
            }
            else if(hit.collider.CompareTag("Craft"))
            {
                if (card.info.Type == "Resource")
                {
                    bool isActive = true;
                    int MaxCapacity = GameManager.Instance.MaxCapacity;
                    CardSelectScript[] Cards = hit.collider.GetComponentsInChildren<CardSelectScript>();
                    for (int i = 0; i < Cards.Length; i++)
                    {
                        if (Cards[i].card.info.name == card.info.name)
                        {
                            if (Cards[i].count < MaxCapacity)
                            {
                                Cards[i].count++;
                                hit.collider.GetComponent<CraftScript>().PlaceCard(card.info.name);
                                count--;
                                isActive = false;
                                Update2();
                                break;
                            }
                        }
                    }
                    if (isActive)
                    {
                        if (count > 1)
                        {
                            isCraft = true;
                            GameObject newCard = Instantiate(gameObject);
                            CardSelectScript car = newCard.GetComponent<CardSelectScript>();
                            hit.collider.GetComponent<CraftScript>().PlaceCard(card.info.name, newCard.gameObject);
                            car.isCraft = true;
                            isCraft = false;
                            car.size = new Vector3(0.2f, 0.2f,0.2f);
                            car.bigSize = new Vector3(0.45f, 0.45f,.45f);
                            car.posDif = new Vector3(0, 1, 0);
                            car.count = 1;
                            
                            count--;
                            car.OnMouseExit();
                            Update2();
                            car.Update2();
                        }
                        else
                        {
                            hit.collider.GetComponent<CraftScript>().PlaceCard(card.info.name, card.gameObject);
                            isCraft = true;
                            size = new Vector3(0.2f, 0.2f,.2f);
                            bigSize = new Vector3(0.45f, 0.45f,0.45f);
                            posDif = new Vector3(0, 1, 0);
                            Update2();
                        }
                        
                    }

                    OnMouseExit();
                }
                else
                {
                    OnMouseExit();
                }
            }

            return pos;
        }

        return Vector3.zero;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
