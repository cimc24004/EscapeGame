using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.OdinInspector;
[Serializable]
[CreateAssetMenu(menuName = "MyScriptable/CreateItemData")]
public class ItemList : ScriptableObject
{
    // public string ItemID;
    [PreviewField]
    public Sprite ItemIcon;
    public int MoneyValue;
    public string ItemName;
    public string ItemDescription;
    public float AttackPower;
    public float LifeUp;
    public float DefensePower;

    public float SpeedUpPower;

    public enum ItemType{
        consumption,
        Quest
    }

    
}
