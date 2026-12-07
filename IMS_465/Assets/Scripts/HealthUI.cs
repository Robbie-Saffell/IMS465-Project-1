using UnityEngine;
using UnityEngine.UI; // Needed for connecting to UI elements (Image in this case)
using System;

public class Prj1HealthUI : MonoBehaviour
{
    // Events
    public static Action PlayerDeath;
    // GameObjects
    public Prj1HealthUI HUI;
    public GameObject Player;
    public GameObject PlayerPrefab;
    // Ints
    public int health = 3;
    // Images
    public Image heart1;
    public Image heart2;
    public Image heart3;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    private void OnEnable()
    {
        PlayerController.UITakeDamage += UITakeDamage; // Setup the observer for detecting TakeDamage event
        health = 3;
        heart1.enabled = true;
        heart2.enabled = true;
        heart3.enabled = true;
    }
    private void OnDisable()
    {
        Weapon.TakeDamage -= UITakeDamage; // Close the observer to prevent data leak
    }
    // Take damage gets activated by the broadcast signal from the enemy script detecting collision
    public void UITakeDamage()
    {
        health--;
        if (health == 2)
        {
            heart3.enabled = false;
        } else if (health == 1)
        {
            heart2.enabled = false;
        } else
        {
            heart1.enabled = false;
            HUI.enabled = false;
            KillPlayer();
            HUI.enabled = true;
        }
    }
    public void KillPlayer()
    {
        // Destroy current player object
        GameObject.Destroy(Player);
        // Make a new one
        Vector3 spawn = new Vector3(0, 1, -2);
        Player = Instantiate(PlayerPrefab, spawn, Quaternion.identity);
        health = 3;
    }
}
