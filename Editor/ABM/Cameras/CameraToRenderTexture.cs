using UnityEngine;
using UnityEditor;

namespace SDK.Cameras
{
    public class CameraToRenderTexture : MonoBehaviour
    {
        public static void Capture()
        {
            // Get the currently selected object
            GameObject selectedObject = Selection.activeGameObject;

            // If the selected object is not a camera, return
            if (selectedObject == null || selectedObject.GetComponent<Camera>() == null)
            {
                Debug.LogWarning("Selected object is not a camera.");
                return;
            }

            // Get the camera component
            Camera camera = selectedObject.GetComponent<Camera>();

            // If the camera doesn't have a render texture assigned, return
            if (camera.targetTexture == null)
            {
                Debug.LogWarning("Camera does not have a RenderTexture assigned.");
                return;
            }

            // Get the camera's render texture
            RenderTexture renderTexture = camera.targetTexture;

            // Set the camera's target texture
            camera.targetTexture = renderTexture;

            // Render the camera's point of view to the render texture
            camera.Render();

            Debug.Log("Camera render captured to RenderTexture.");
        }
    }
}