using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public int maxPopulation, population, MaxCapacity;

    private InputSystem_Actions InputAction;

    public static GameManager Instance;
    public bool isUIInteracting = false;
    public GameObject cardPanel, cardTemplate;
    public List<RecipeScript> recipeScript;
    public Building building;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        


    }

    void Start()
    {
       
    }




   

    public CardSelectScript CreateCard(string name)
    {
        GameObject newCard = Instantiate(cardTemplate);
        newCard.GetComponent<CardScript>().info = Resources.Load<CardObje>($"Cards Scriptable/{name}");
        newCard.transform.SetParent(cardPanel.transform);
        newCard.GetComponent<CardSelectScript>().OnMouseExit();
        UpdateCardnumber();
        return newCard.GetComponent<CardSelectScript>();
    }
    public void AddCard(string name)
    {
        bool isActive = true;
        CardSelectScript[] Cards = cardPanel.GetComponentsInChildren<CardSelectScript>();
        for (int i = 0; i < Cards.Length; i++)
        {
            if (Cards[i].card.info.name == name)
            {
                if (Cards[i].count < MaxCapacity)
                {
                    Cards[i].count++;
                    isActive = false;
                    Cards[i].OnMouseExit();
                    UpdateCardnumber();
                    break;
                }
            }
        }
        if (isActive)
        {
            CreateCard(name);
        }

    }

    public bool AddCardBool(string name)
    {
        CardSelectScript[] Cards = cardPanel.GetComponentsInChildren<CardSelectScript>();
        for (int i = 0; i < Cards.Length; i++)
        {
            if (Cards[i].card.info.name == name)
            {
                if (Cards[i].count < MaxCapacity)
                {
                    Cards[i].count++;

                    Cards[i].OnMouseExit();
                    UpdateCardnumber();
                    return true;

                }
            }
        }
        UpdateCardnumber();
        return false;

    }
    public void UpdateCardnumber()
    {
        List<CardSelectScript> cards =  cardPanel.GetComponentsInChildren<CardSelectScript>().ToListPooled();
       
        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i].count < MaxCapacity)
            {
                for (int a = i + 1; a < cards.Count; a++)
                {
                    if (cards[i].card.info.name == cards[a].card.info.name)
                    {
                        if (cards[i].count + cards[a].count <= MaxCapacity)
                        {
                            cards[i].count += cards[a].count;
                            Destroy(cards[a].gameObject);
                            cards.Remove(cards[a]);
                        }
                        else
                        {
                            int count = cards[i].count + cards[a].count;
                            count -= MaxCapacity;
                            cards[i].count = MaxCapacity;
                            if (count > MaxCapacity)
                            {
                                cards[a].count = MaxCapacity;
                                count -= MaxCapacity;
                                while (count <= 0)
                                {
                                    if (count > MaxCapacity)
                                    {
                                        CardSelectScript newcard = CreateCard(cards[i].name);
                                        newcard.count = MaxCapacity;
                                        count -= MaxCapacity;
                                    }
                                    else
                                    {
                                        CardSelectScript newcard = CreateCard(cards[i].name);
                                        newcard.count = count;
                                        if (count < MaxCapacity)
                                        {
                                            cards.Add(newcard);
                                        }
                                        count = 0;
                                    }
                                }
                            }
                            else
                            {
                                cards[a].count = count;
                                count = 0;
                            }


                        }
                    }
                }
            }
            else if (cards[i].count > MaxCapacity)
            {
                int count = cards[i].count;
                cards[i].count = MaxCapacity;
                count -= MaxCapacity;

                for (int a = i + 1; a < cards.Count; a++)
                {
                    if (cards[i].card.info.name == cards[a].card.info.name)
                    {
                        while (count <= 0)
                        {

                            if (count > MaxCapacity)
                            {
                                CardSelectScript newcard = CreateCard(cards[i].name);
                                newcard.count = MaxCapacity;
                                count -= MaxCapacity;
                            }
                            else
                            {
                                CardSelectScript newcard = CreateCard(cards[i].name);
                                newcard.count = count;
                                if (count < MaxCapacity)
                                {
                                    cards.Add(newcard);
                                }
                                count = 0;

                            }
                        }
                    }

                }
                while (count <= 0)
                {
                    if (count <= MaxCapacity)
                    {
                        CardSelectScript newcard = CreateCard(cards[i].name);
                        newcard.count = count;
                        cards.Add(newcard);
                        count = 0;
                    }
                    else
                    {
                         CardSelectScript newcard = CreateCard(cards[i].name);
                        newcard.count = MaxCapacity;
                       
                        count -= MaxCapacity;
                    }

                }


            }
        }
    }

}



  

