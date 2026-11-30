using UnityEngine;

public class DoorScript : MonoBehaviour
{
  
    private GameObject Player;
    public AudioSource sound;
    private PlayerStats playerStats;




    private void Awake()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        playerStats = Player.GetComponent<PlayerStats>();

    }




    private void OnCollisionEnter2D(Collision2D Player)
    {
       
    

        if (playerStats != null)
        {

            if (playerStats.hasKey)
            {
                Debug.Log("unlocked");
                Destroy(gameObject);
                playerStats.hasKey = false;

            }
           
        }
      
    }
}
