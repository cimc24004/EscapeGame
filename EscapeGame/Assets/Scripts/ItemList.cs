using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.OdinInspector;
[Serializable]
[CreateAssetMenu(menuName = "MyScriptable/CreateItemData")]
public class ItemList : SerializedScriptableObject
{
    public string ItemName;
    public Sprite ItemIcon;
    public int MoneyValue;
    [TextArea]
    public string ItemDescription;
    public float AttackPower;
    public float HealPower;
    public float DefensePower;
    public float SpeedUpPower;
}
