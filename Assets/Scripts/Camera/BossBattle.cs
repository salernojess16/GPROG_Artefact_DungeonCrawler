using UnityEngine;

public class BossBattle : ICameraStrategy
{
   
    public float lerpSpeed = 1.25f;
    private float ZoomInAmount = 6f;
    private float zoom;
    private float MaxZoomedIn = 6f;
    private bool hasInitialised = false; //not a monobehavour 


    public void UpdateCamera(Camera camera)
    {
        if (!hasInitialised)
        {
            zoom = camera.orthographicSize;
            hasInitialised = true;

        }

        zoom = Mathf.Lerp(zoom, ZoomInAmount, Time.deltaTime * lerpSpeed);

        if (zoom <= MaxZoomedIn)
        {
            zoom = MaxZoomedIn;
        }

        camera.orthographicSize = zoom;





    }
}


