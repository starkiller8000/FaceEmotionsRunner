using UnityEngine;

public class BackgroundCamera : MonoBehaviour
{
    private WebCamTexture webcamTexture;
    private Renderer quadRenderer;
    void Start()
    {
        webcamTexture = new WebCamTexture();
        quadRenderer = GetComponent<Renderer>();
        quadRenderer.material.mainTexture = webcamTexture;
        webcamTexture.Play();
    }

}
