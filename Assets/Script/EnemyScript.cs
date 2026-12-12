using System.Collections;
using CustomPathfinding;
using UnityEngine;
using UnityEngine.UI;

public class EnemyScript : MonoBehaviour
{
    public StatScript stat;
    public Image healtBar;
    public float SearchDistance=100;
    public GameObject Target;
    public PlayerCommandBrain pcb;
           float distance = 3;
    public bool isFigthing;
 
    void Start()
    {
        StartCoroutine(SearchForTarget());
    }

    // Update is called once per frame
    void Update()
    {
        healtBar.fillAmount=stat.healt/stat.maxHealt;
        
    }

    IEnumerator SearchForTarget()
    {

        while(Target==null)
        {
            Target=FindClosestObj("Agent",SearchDistance,LayerMask.GetMask("agent"));
            yield return new WaitForSeconds(1);

        }
        if(Target!=null)
        {
            if(!isFigthing)
            {
                StartCoroutine(Figth());  
              
            }
            
             yield return new WaitForSeconds(1);
        }

    }
    IEnumerator Figth()
    {
         isFigthing=true;
        while(distance>=2)
        {
            distance=Vector3.Distance(Target.transform.position,transform.position);
            pcb.MoveToLocation(Target.transform.position);
            yield return new WaitForSeconds(.25f);
            
        }
        while(Target!=null)
        {
              distance =Vector3.Distance(Target.transform.position,transform.position);
        
             pcb.MoveToLocation(Target.transform.position);
            if(distance<=2)
            {
                 Target.GetComponent<StatScript>().healt-=stat.power;
                
            }
            yield return new WaitForSeconds(1);
           
        }
          isFigthing=false;
    }
    

    public GameObject FindClosestObj(string tag1,float SearchDistance,LayerMask layer)
    {
        
        Collider[] Items = Physics.OverlapSphere(transform.position, SearchDistance, layer);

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
}
