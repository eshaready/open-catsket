using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Character", menuName = "Character")]
public class Character : ScriptableObject
{
    public string charName;
    public Sprite neutral;
    public Sprite happy;
    public Sprite sad;
    public Sprite excited;
    public Sprite confused;
    public Sprite extra;
}