using UnityEngine;

public class Key : MonoBehaviour
{

    private GameObject Player;
    public AudioSource sound;
    private PlayerStats playerStats;




    private void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        playerStats = Player.GetComponent<PlayerStats>();

    }




    private void OnCollisionEnter2D(Collision2D Player)
    {

        if (playerStats != null)
        {

            playerStats.hasKey = true;
            Destroy(gameObject);
        }

      
    }
}


