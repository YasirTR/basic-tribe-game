using UnityEngine;

public class BuildingScript : MonoBehaviour
{
    public int level;
    public bool isHouse,isStorage;
    public GameManager gm;
    void Start()
    {
        gm=GameObject.Find("GameManager").GetComponent<GameManager>();
        if(isHouse)
        {
            gm.maxPopulation+=(level*3)-1;
        }
        if(isStorage)
        {
            gm.MaxCapacity+=(level*150)-100;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
