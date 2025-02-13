using UnityEngine;

public class BackgroundCamera : MonoBehaviour
{
    private WebCamTexture webcamTexture;
    public GameObject panel;
    void Start()
    {
        if (WebCamTexture.devices.Length > 0)
        {
            webcamTexture = new WebCamTexture(WebCamTexture.devices[0].name); // Using the first available camera
            Renderer panelRenderer = panel.GetComponent<Renderer>();

            if (panelRenderer != null)
            {
                panelRenderer.material.mainTexture = webcamTexture;
                webcamTexture.Play();
            }
            else
            {
                Debug.LogError("Renderer component missing on the panel GameObject.");
            }
        }
        else
        {
            Debug.LogError("No webcam devices found.");
        }
    }
}
