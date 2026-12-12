using UnityEngine;

public class StatScript : MonoBehaviour
{
    [Header("stat")]
    [Range(0.0f, 100.0f)] 
    public float healt;
    public float maxHealt;
     [Range(0.0f, 100.0f)] 
    public float hunger;
    [Range(0.0f, 100.0f)] 
    public float sleepness;  
    public float moveSpeed,slowMoveSpeed,power,power2,defence,defence2;
     public float workingTime;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
