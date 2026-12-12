using System.Collections.Generic;
using UnityEngine;
using System.Collections;
public class ResourceGeneretor : MonoBehaviour
{
    public GameObject[] resources;
    public int maxCount;
    public List<GameObject> count;
    public float radius;
    void Start()
    {
        Generet();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Generet()
    {
        int c = maxCount-count.Count;
        for(int i =0; i<c; i++)
        {
            Vector3 pos= new Vector3(Random.Range(-radius,radius),0,Random.Range(-radius,radius));
            int re =Random.Range(0,resources.Length);
            Instantiate(resources[re],pos,Quaternion.identity);
        }
    }
    
}
