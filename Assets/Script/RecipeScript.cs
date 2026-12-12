using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "RecipeScript", menuName = "Scriptable Objects/RecipeScript")]
public class RecipeScript : ScriptableObject
{
    public List<string> Recipes;
    public string Name;

}
