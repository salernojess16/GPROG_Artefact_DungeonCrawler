using UnityEngine;

public class BossBattle : ICameraStrategy
{
   
    public float lerpSpeed = 3f;
    private float ZoomInAmount = 4.5f;
    private float zoom;
    private float MaxZoomedIn = 4f;
    private Vector3 offset = new Vector3(0,0,-3); //fix the bug where it changes z 
    private bool hasInitialised = false; //not a monobehavour 
    private Transform boss;


    public void UpdateCamera(Camera camera)
    {
        if (!hasInitialised)
        {
        
            zoom = camera.orthographicSize;
            hasInitialised = true;

           
        }

        Vector3 targetPosition = boss.position + offset;
         camera.transform.position = Vector3.Lerp(camera.transform.position, targetPosition, lerpSpeed * Time.deltaTime);
        zoom = Mathf.Lerp(zoom, ZoomInAmount, Time.deltaTime * lerpSpeed);

        if (zoom <= MaxZoomedIn)
        {
          zoom = MaxZoomedIn;
        }

       
        camera.orthographicSize = zoom;




    }


    public BossBattle(Transform boss)
    {
        this.boss = boss;
    }
}


