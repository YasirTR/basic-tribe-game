using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardScript : MonoBehaviour
{
    public Image sprite,template;

    public TextMeshProUGUI nameT,DescriptionT,Count;
    public CardObje info;
    void Start()
    {
        UpdateInfo();
    }


    public void UpdateInfo()
    {
        sprite.sprite = info.sprite;
        template.sprite = info.Template;
        nameT.text = info.name;
        DescriptionT.text = info.description;
    }
    public void SetTransparant()
    {
        sprite.color = new Color32(255, 255, 255, 50);
        template.color = new Color32(255, 255, 255, 50);
        nameT.color = new Color32(255, 255, 255, 50);
        DescriptionT.color = new Color32(255, 255, 255, 50);
    }
    public void setColor()
    {
        sprite.color = new Color32(255, 255, 255, 255);
        template.color = new Color32(255, 255, 255, 255);
        nameT.color = new Color32(255, 255, 255, 255);
        DescriptionT.color = new Color32(255, 255, 255, 255);
    }
    
    void Update()
    {
        
    }
}
