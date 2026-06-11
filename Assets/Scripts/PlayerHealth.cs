using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 3;

    // Denne funktion bliver kaldt af fjenden, når de rammer player i enemy scriptet
    public void TakeDamage(int damageAmount)
    {
        // Trækker skaden fra spillerens liv
        health -= damageAmount;

        Debug.Log("Spilleren tog skade. Liv tilbage: " + health);

        // Hvis livet rammer nul (eller under), er spilleren død
        if (health <= 0)
        {
            Debug.Log("Spilleren er død");

            Destroy(gameObject); 
        }
    }
}