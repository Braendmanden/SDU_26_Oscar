using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public List<Item> inventory = new List<Item>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Weapon w = new Weapon();
        w.name = "Greatsword of Death";
        w.damage = 10;
        w.durability = 10;
        HealthPotion p = new HealthPotion();
        p.name = "Ultra health-potion";
        p.weight = 1;
        p.restoreAmount = 9001;
        p.numberOfItem = 3;
        Food f = new Food();
        f.name = "GreatPasta of Yum";
        f.weight = 1;
        f.foodValue = 10;
        f.numberOfItem = 20;
        inventory.Add(w);
        inventory.Add(p);
        inventory.Add(f);

        //Item i = new Item();
        //inventory.Add(i);
    }

    // Update is called once per frame
    void Update()
    {
        Item itemToUse = null;
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            itemToUse = inventory[0];
        }
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            itemToUse = inventory[1];
        }
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            itemToUse = inventory[2];
        }
        if (itemToUse != null)
        {
            itemToUse.OnUse();
            if (itemToUse is ConsumableItem)
            {
                if (((ConsumableItem)itemToUse).numberOfItem <= 0)
                    inventory.Remove(itemToUse);
            }
        }
    }
}

/// Food
/// Money
/// Trash
/// Tools (Weapons)
/// Potions
/// 

public abstract class Item
{
    public string name;
    public int weight;

    public abstract void OnUse();
}

public abstract class ConsumableItem : Item
{
    public int numberOfItem;
    public override void OnUse()
    {
        numberOfItem--;
        Debug.Log("item: " + name + " \t uses left: " + numberOfItem);
    }
}
public class Weapon : Item
{
    public int damage;
    public int durability;

    public override void OnUse()
    {
        // enemyhp -= damage;
        durability--;
            Debug.Log("Damaged enemy by " + damage + ". Durability " + durability);
    }
}
public class HealthPotion : ConsumableItem
{
    public int restoreAmount;

    public override void OnUse()
    {
            // hp += restoreAmount;
            Debug.Log("Healed by " + restoreAmount);
            base.OnUse();
    }
}
public class Food : ConsumableItem
{
    public int foodValue;

    public override void OnUse()
    {
            // hunger += foodValue;
            Debug.Log("Eaten " + foodValue);
            base.OnUse();
    }
}
