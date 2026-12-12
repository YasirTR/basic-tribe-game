using System.Collections;
using CustomPathfinding;
using TMPro;
using UnityEngine;

public class SetInfoScript : MonoBehaviour
{
    public MouseController mc;
    public GameObject panel;
    public TextMeshProUGUI[] Texts;
    public GameObject agent;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ClosePanel(){panel.SetActive(false); agent=null;}
    public void ListStat()
    {
        if(mc.selectedAgents.Count==1)
        {
            agent=mc.selectedAgents[0].gameObject;
            panel.SetActive(true);
            StatScript stat = mc.selectedAgents[0].gameObject.GetComponent<StatScript>();
            Texts[0].text= stat.healt.ToString();
            Texts[1].text= stat.power.ToString();
            Texts[2].text= stat.defence.ToString();
            Texts[3].text= stat.sleepness.ToString();
            Texts[4].text= stat.hunger.ToString();
            StartCoroutine(UpdateList());

        }
    }
    IEnumerator UpdateList()
    {

        while(agent!=null)
        {

            StatScript stat = mc.selectedAgents[0].gameObject.GetComponent<StatScript>();
            Texts[0].text= stat.healt.ToString("F1");
            Texts[1].text= stat.power.ToString();
            Texts[2].text= stat.defence.ToString();
            Texts[3].text= stat.sleepness.ToString("F1");
            Texts[4].text= stat.hunger.ToString();
            yield return new WaitForSeconds(0.1f);
        }
           

        
    }
}
