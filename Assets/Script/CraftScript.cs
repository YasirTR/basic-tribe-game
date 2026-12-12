using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class CraftScript : MonoBehaviour
{
    public GameObject CardTemplate,previewCard;
    public List<string> placedCards;
    public GameObject cardPos, hand;
    public List<RecipeScript> r;
    

    void Start()
    {
        hand = GameObject.FindGameObjectWithTag("Hand");
        r = GameManager.Instance.recipeScript;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void PlaceCard(string name, GameObject card = null)
    {
        if (card != null)
        {
            card.transform.SetParent(cardPos.transform);
            card.GetComponent<CardSelectScript>().gl = card.transform.
            GetComponentInParent<GridLayoutGroup>();
        }

        placedCards.Add(name);
        CraftItem(placedCards);
        //GameManager.Instance.CraftItem(placedCards);  
    }
    public void CreateCard(string name)
    {
        GameObject newCard = Instantiate(CardTemplate);
        newCard.GetComponent<CardScript>().info =
        Resources.Load<CardObje>($"Cards Scriptable/{name}");

        placedCards.Clear();
        int count = cardPos.transform.childCount;
        for (int i = 0; i < count; i++)
        {
            Destroy(cardPos.transform.GetChild(i).gameObject);

        }
        newCard.transform.SetParent(hand.transform);
        CardSelectScript cardSelectScript = newCard.GetComponent<CardSelectScript>();
        //cardSelectScript.isCraft = true;
        cardSelectScript.gl = hand.GetComponentInParent<GridLayoutGroup>();
        cardSelectScript.OnMouseExit();

    }
    public void removeCard(string name)
    {
        placedCards.Remove(name);
    }
    public void OnMouseClickPreview()
    {
        CreateCard(previewCard.GetComponent<CardScript>().info.Name);
        placedCards.Clear();
        previewCard.SetActive(false);
    }
    public void CraftItem(List<string> Resource)
    {

        Resource.Sort();
        string key = string.Join("_", Resource);
        bool flag = false;
        for (int i = 0; i < r.Count; i++)
        {
            string value = string.Join("_", r[i].Recipes);
            if (key == value)
            {

                previewCard.gameObject.SetActive(true);
                CardSelectScript card = previewCard.GetComponent<CardSelectScript>();
                card.card.info = Resources.Load<CardObje>($"Cards Scriptable/{r[i].Name}");
                Debug.Log(card.card.info.Name);
                card.card.UpdateInfo();
                card.isCraft = false;
                flag = true;
                break;
            }
        }
        if(!flag)
        {
             previewCard.gameObject.SetActive(false);
        }

    }
}
