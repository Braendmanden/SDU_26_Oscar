using UnityEngine;

public class VegetarianEnemy : Enemy
{
    /// We want a special type of enemy that eats food, rather than attacking the player
    /// It should:
    /// - look for the closes food and pick that as a target
    /// - move towards that food item
    /// - delete the food item once it reaches it
    /// - if there's no food, it could choose to either:
    ///   - attack the player
    ///   - move randomly
    ///   - die
    ///   
    ///   Stuff to do:
    /// - In VegetarianEnemy:
    ///   - do we need any variables for our enemy?
    ///   - do we need to override any of the methods in Enemy?
    ///     - do we need to change some methods in Enemy to make them overridable?
    /// - In the editor:
    ///   - make a prefab for the new enemy gameobject
    /// - In BoardManager:
    ///   - you could just drag the new vegetarian enemy in the enemyPrefab slot
    ///   - (bonus) could we expand BoardManager to choose between the 3 enemies we now have? 
    ///     - hint: maybe a list can help?
}
