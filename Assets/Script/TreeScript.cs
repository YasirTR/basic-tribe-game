using UnityEngine;

public class TreeScript : MonoBehaviour
{
    public float health;
    public GameObject Wood;
        void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void getdamage(float damage)
    {
        health-=damage;
        if(health<=0)
        {
            int r = Random.Range(1,4);
            for(int i=0; i<r;i++)
            {
                GameObject newWood= Instantiate(Wood);
                float z = transform.position.z;
                float x= transform.position.x;
            Vector3 randomV=new Vector3(Random.Range(x-1f,x+1f),transform.position.y,
            Random.Range(z-1f,z+1f));
               
                newWood.transform.position= randomV;
                
            }
            
            Destroy(gameObject);
        }
       
    }
}
