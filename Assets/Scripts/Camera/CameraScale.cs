using Unity.Cinemachine;
using UnityEngine;


public class CameraScale : MonoBehaviour
{
    [SerializeField] private CinemachineCamera mainCamera;
    private float defCameraSize = 5 * (1920f / 1080f);
    private float aspectRatio => (float)Screen.width / (float)Screen.height;
    void Update()
    {
        mainCamera.Lens.OrthographicSize = defCameraSize / aspectRatio;
    }
}
