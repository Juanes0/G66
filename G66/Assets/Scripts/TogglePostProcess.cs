using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class TogglePostProcess : MonoBehaviour
{
    public PostProcessVolume postProcess;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            postProcess.enabled = !postProcess.enabled;
            Debug.Log("Post Processing " + (postProcess.enabled ? "activado" : "desactivado"));
        }
    }
}
