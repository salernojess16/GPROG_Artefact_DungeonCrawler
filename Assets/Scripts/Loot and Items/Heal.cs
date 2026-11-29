using UnityEngine;

public class Heal : MonoBehaviour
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
            sound.pitch = Random.Range(0.8f, 1.2f);
            AudioSource.PlayClipAtPoint(sound.clip, transform.position);
            playerStats.Heal();
            Destroy(gameObject);
        }
        
    }

}

