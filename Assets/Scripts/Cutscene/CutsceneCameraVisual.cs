using System;
using UnityEngine;

public class CutsceneCameraVisual : MonoBehaviour
{
    [SerializeField] private Camera cutsceneCamera;
    [SerializeField] private float[] cameraSizeArray; //one zoom level per cutscene step. A smaller size is a closer shot
    [SerializeField] private float zoomSpeed = 2.5f;

    private float targetCameraSize;

    private void Start()
    {
        IntroCutsceneManager.Instance.OnStepChanged += IntroCutsceneManager_OnStepChanged;

        //the first step has already begun when this object is switched on, so start on its zoom level
        targetCameraSize = cameraSizeArray[0];
        cutsceneCamera.orthographicSize = targetCameraSize;
    }

    private void Update()
    {
        //Lerp a little toward the target every frame, which gives a zoom that starts fast and eases out
        cutsceneCamera.orthographicSize = Mathf.Lerp(cutsceneCamera.orthographicSize, targetCameraSize, zoomSpeed * Time.deltaTime);
    }

    private void IntroCutsceneManager_OnStepChanged(object sender, EventArgs e)
    {
        targetCameraSize = cameraSizeArray[IntroCutsceneManager.Instance.GetStepIndex()];
    }
}
