using Unity.Cinemachine;
using UnityEngine;


public class CameraScale : MonoBehaviour
{
    [SerializeField] private CinemachineCamera mainCamera;
    private float defCameraSize => (-2.25f * aspectRatio + 9f) * aspectRatio;
    private float aspectRatio => (float)Screen.width / (float)Screen.height;
    void Update()
    {
        mainCamera.Lens.OrthographicSize = defCameraSize / aspectRatio;
    }
}
