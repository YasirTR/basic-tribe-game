using CustomPathfinding;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class HumanController : MonoBehaviour
{
    public enum Work
    {
        None,
        Gathering,
        ToStorage,
        Going,
        Attack,
            }
   
    [Header("other")]

    [Range(0.0f, 10.0f)] 
   
    bool Sleepping;
    public Work activeWork;
    [SerializeField] public GameObject target,target2;
    public InventoryItem[] Inventory;
    public InventoryItem[] equipment;

    public LayerMask buildingLayer;
    public bool working;
    public PlayerCommandBrain pcb;
    [SerializeField]public GameManager GM;
    Coroutine GatheringCoroutine;
    public StatScript stat;
    void Awake()
    {
       
        GM=GameObject.Find("GameManager").GetComponent<GameManager>();
        StartCoroutine( CheckStats());
        StartCoroutine(UpdateStats());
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
   
    public IEnumerator GoToSleep(Transform tar)
    {
        while(Vector3.Distance(transform.position,tar.position)>=2)
        {
            yield return new WaitForSeconds(1);
        }
        while(Vector3.Distance(transform.position,tar.position)<2)
        {
            Sleepping=true;
            if(stat.sleepness>=99)
            {
                Sleepping=false;
                break;
            }
             yield return new WaitForSeconds(2);
        }
    }
    void Update()
    {
      
        if(working)
        {
            stat.workingTime+=Time.deltaTime*0.2f;
        }  
        else
        {
            stat.workingTime-=Time.deltaTime*0.1f;
        }
        if(Sleepping)
        {
           stat.sleepness+=Time.deltaTime*0.5f;
        }
        else
        {
             stat.sleepness-=Time.deltaTime*0.1f;
        }
    }
    public void SetWork(Work w)
    {
        if (!working)
        {
            activeWork=w;
            switch (w)
            {
                case Work.Gathering:
                    ChechForStorage();
                    working = true;
                   
                    break;
                case Work.ToStorage:
                    break;
                case Work.Going:
                    
                    working = true;
                    break;

                default:
                    break;
            }
        }
        

    }
    IEnumerator CheckStats()
    {
        while(true)
        {
           
            stat.hunger--;
            if(stat.workingTime>5)
            {
                stat.hunger-=0.5f;
                stat.sleepness-=0.5f;
            }
            if(stat.hunger<20)
            {
                stat.healt-=0.25f;
            }
            if(stat.sleepness<50)
            {
                pcb.legs.moveSpeed=stat.slowMoveSpeed;
            }
            else
            {
                 pcb.legs.moveSpeed=stat.moveSpeed;
            }
            yield return new WaitForSeconds(10);
        }
    }
    IEnumerator UpdateStats()
    {
        while (true)
        {
             stat.power = stat.power2;
             stat.defence=stat.defence2;
            for(int i =0; i<equipment.Length;i++)
            {
                switch(equipment[i].itemName)
                {
                    case "Stick":
                    stat.power+=0.25f;
                        break;
                    case "Wooden Sword":
                        stat.power+=0.5f;
                    break;

                    case"Lether Cloth":
                        stat.defence+=1;
                    break;

                default:
                break;
                }
          
            }

            yield return new WaitForSeconds(.5f);
        }  
    }

    
    public int EmptySlotNumber(string id)
    {
         int emptyslot=0;
        for(int i =0; i<Inventory.Length;i++)
         {
            if(Inventory[i].itemName==null || Inventory[i].itemName=="")
            {
                  emptyslot++;
            }
            else if(Inventory[i].itemName==id && Inventory[i].amount<Inventory[i].capacity)
            {
                emptyslot++;
            }
        }
        return emptyslot;
    }

    public void ChechForStorage()
    {
        int a= EmptySlotNumber("");
        if(a>=2)
        {
            if(GatheringCoroutine==null)
            {
                 GatheringCoroutine=StartCoroutine( Gathering(target.tag,1,5));
            }
            else
            {
                  StopCoroutine(GatheringCoroutine);
                 GatheringCoroutine=StartCoroutine( Gathering(target.tag,1,5));
            }
           
           
        }
        else
        {
            pcb.MoveToLocation(FindClosestObj("Storage",100,buildingLayer).transform.position);
            StartCoroutine(ClearingInv(target));
        }

    }
  public IEnumerator Gathering(string id, int amount, int maxStackLimit)
{
   
    while (target != null) 
    {
         if(activeWork!=Work.Gathering)
        {
            yield return null;
            working=false;
            GatheringCoroutine = null;
            break;
            
        }   
        int a= EmptySlotNumber(id);
        if(a<1)
        {
            GameObject Co=FindClosestObj("Storage",100,buildingLayer);
            StartCoroutine(goToStorage(Co.transform));
            pcb.MoveToLocation(Co.transform.position);
            target2=target;
            target=null;
        }
        else
        {
              
            
            ItemScript item= target.GetComponent<ItemScript>();
            if(item.count>0)
            {
                if (Vector3.Distance(target.transform.position, gameObject.transform.position) >= 2f)
                {
                    yield return null;
                }
                else
                {
                    if(target.CompareTag("Tree"))
                    {

                            if(ChechForType("Axe"))
                            {
                                target.GetComponent<TreeScript>().getdamage(stat.power);
                            }
                            else
                            {
                                GatheringCoroutine = null;
                                yield return null;
                                break;
                            }
                            
                    }
                    else if(target.CompareTag("Rock"))
                        {
                            if(ChechForType("Pickaxe"))
                            {
                                target.GetComponent<TreeScript>().getdamage(stat.power);
                               
                            }
                            else
                            {
                                GatheringCoroutine = null;
                                yield return null;
                                break;
                            }
                        }
                    else
                    {
                        addItem(amount, id);
                        item.count-=amount;
                    }
                    
                    yield return new WaitForSeconds(1f);
                }
            }
            else
            {
                Destroy(target);
                working=false;
                GatheringCoroutine = null;
                break;
            }
          
        }  
       
       
    }
}
    public void addItem(int amount,string id)
    {
        
        for(int i =0; i<Inventory.Length;i++)
         {
            if(Inventory[i].itemName==null || Inventory[i].itemName=="")
            {
                Inventory[i].itemName=id;
                Inventory[i].amount+=amount;
                break;
            }
            else if(Inventory[i].itemName==id && Inventory[i].amount<Inventory[i].capacity)
            {
                Inventory[i].amount+=amount;
                break;
            }
        }
    }
    public IEnumerator ClearingInv(GameObject tar)
    {
        while(Vector3.Distance(tar.transform.position,transform.position)>=2)
        {
            yield return new WaitForSeconds(1);

        }

        for(int i =0;i<Inventory.Length;i++)
        {
            for(int a = 0; a<Inventory[i].amount;a++)
            {
                GM.AddCard(Inventory[i].itemName);
            }
            Inventory[i].itemName=null;
            Inventory[i].amount=0;
            
        }
        working=false;

    }

    public IEnumerator goToStorage(Transform tar)
    {
        while (Vector3.Distance(tar.position, gameObject.transform.position) >= 2)
        {
            yield return new WaitForSeconds(0.5f);
        }
        for (int i = 0; i < Inventory.Length; i++)
        {
             for(int a = 0; a<Inventory[i].amount;a++)
            {
                GM.AddCard(Inventory[i].itemName);
            }
            Inventory[i].itemName = null;
            Inventory[i].amount = 0;

        }
        if (target2 != null)
        {
            target = target2;
            target2 = null;
            pcb.MoveToLocation(target.transform.position);
            if (GatheringCoroutine == null)
            {
                GatheringCoroutine = StartCoroutine(Gathering(target.tag, 1, 5));
            }
            else
            {
                StopCoroutine(GatheringCoroutine);
                GatheringCoroutine = StartCoroutine(Gathering(target.tag, 1, 5));
            }
            working = false;
        }

    }


    public IEnumerator Attack(GameObject tar)
    {
        while(Vector3.Distance(transform.position,tar.transform.position)>2)
        {
            yield return new WaitForSeconds(0.25f);
        }
        while(tar!=null && Vector3.Distance(transform.position,tar.transform.position)<=2)
        {
            tar.GetComponent<StatScript>().healt-= stat.power/2f;
              yield return new WaitForSeconds(0.5f);
        }

        
    }

public bool ChechForType(string type)
    {
        for(int i =0; i<equipment.Length;i++)
        {
            if(equipment[i].type==type)
            {
                
                return true;
              
            }
        }
        return false;
    }
    public int ChechForEquipmentSlot()
    {   
    for(int i =0; i<equipment.Length;i++)
        {
            if(equipment[i].itemName=="" ||equipment[i].itemName==null )
            {
                
                return i;
              
            }
        }
        return -1;
    }

}

