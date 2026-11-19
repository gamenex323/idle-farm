using IdleChef;
using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IdleChef
{


public class MainCameraController : MonoBehaviour
{
    public Transform target;
    public float rotationSpeed = 5f; 
    public float followSpeed = 5f;
    
    [SerializeField] public List<CameraVariation> cameraVariations = new List<CameraVariation>();
    [SerializeField] private int currentCameraVariation;

    private CameraVariation cameraVariation;

    public bool paning;

    private Transform currentPanTarget;

    public bool ray;

    [SerializeField] [ShowIf("ray")] 
    private LayerMask layer;
    [SerializeField] [ShowIf("ray")] 
    private Camera camera;
    [SerializeField] [ShowIf("ray")] 
    private GameObject panel;

    private void OnEnable()
    {
        IdleChefEventController.doCameraPan += DoPan;
    }

    private void OnDisable()
    {
        IdleChefEventController.doCameraPan -= DoPan;
    }

    private void Start()
    {
        cameraVariation = cameraVariations[currentCameraVariation];
        ApplyPreset();
    }

    // ---- [CameraTest] RC "cameraPreset" (locked per install in ABTestConfig). 1 = the scene camera above,
    // unchanged. 2 = Crop to Craft style: 45 deg diagonal, 43 deg tilt, narrow 40 deg lens from farther away.
    // 3 = Township style: 45 deg diagonal, 52 deg tilt, 45 deg lens, closer, pulls back a little per new shelf.
    // Pans use cameraVariation, so the unlock pans follow the preset too.
    private int _preset = 1;
    private float _presetZoom = 1f, _nextZoomCheck;

    private void ApplyPreset()
    {
        _preset = ABTestConfig.CameraPreset;
        if (_preset <= 1) return;
        var cam = GetComponentInChildren<Camera>(true);
        if (cam) cam.fieldOfView = _preset == 2 ? 40f : 45f;
        cameraVariation = BuildPreset(_preset, 1f);
        transform.eulerAngles = cameraVariation.rotationOffset;
        if (target) transform.position = target.position + cameraVariation.offset; // start in place, no drift
    }

    private static CameraVariation BuildPreset(int preset, float zoom)
    {
        float tilt = preset == 2 ? 43f : 52f;
        float yaw = 135f;
        float dist = (preset == 2 ? 46f : 34f) * zoom; // C2C stays inside the 50 m shadow range
        float lift = preset == 2 ? 1.6f : 2.6f; // aim this far in front of the player -> player sits a bit above centre
        var fwd = Quaternion.Euler(tilt, yaw, 0f) * Vector3.forward;
        var flat = new Vector3(fwd.x, 0f, fwd.z).normalized;
        return new CameraVariation
        {
            offset = -flat * lift - fwd * dist,
            rotationOffset = new Vector3(tilt, yaw, 0f),
            lookAt = false
        };
    }

    private void UpdatePresetZoom()
    {
        if (_preset != 3 || Time.time < _nextZoomCheck) return;
        _nextZoomCheck = Time.time + 1f;
        var gm = TheGameManager.Instance;
        float z = gm ? Mathf.Min(1.2f, 1f + .05f * Mathf.Max(0, gm.RackCount - 1)) : 1f;
        if (Mathf.Approximately(z, _presetZoom)) return;
        _presetZoom = z;
        cameraVariation.offset = BuildPreset(3, z).offset; // the follow below eases to it
    }


    private void Update()
    {
        OnMouseDown();
    }

    private void LateUpdate()
    {
        if (target == null || paning)
            return;

        UpdatePresetZoom();

       
        Vector3 desiredPosition = target.position + cameraVariation.offset;
        transform.position = Vector3.MoveTowards(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        if (cameraVariation.lookAt)
        {
            transform.LookAt(target);
        }
        else
        {
            transform.eulerAngles = cameraVariation.rotationOffset;
            //transform.eulerAngles = Vector3.MoveTowards(transform.eulerAngles, cameraVariation.rotationOffset, rotationSpeed * Time.deltaTime);
        }
    }

    public void DoPan(Transform t)
    {
        if(currentPanTarget && t == currentPanTarget)
            return;
        
        currentPanTarget = t;
        
        StartCoroutine(PanWithDelay(currentPanTarget));
    }

    IEnumerator PanWithDelay(Transform t)
    {
        yield return new WaitForSeconds(.6f);
        
        paning = true;
        target = t;
        
        // [CameraPan] smooth pan: eased in/out, duration from the distance, short hold, eased return that
        // keeps following the player while it moves
        Vector3 desiredPosition = target.position + cameraVariation.offset;
        IdleChefEventController.onCameraPanStart?.Invoke();
        float d1 = Mathf.Clamp(Vector3.Distance(transform.position, desiredPosition) / 14f, .8f, 1.5f);
        transform.DOKill();
        transform.DOMove(desiredPosition, d1).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            target = MainPlayer.Instance.transform;
            var start = transform.position;
            float d2 = Mathf.Clamp(Vector3.Distance(start, target.position + cameraVariation.offset) / 14f, .8f, 1.5f);
            DOVirtual.Float(0f, 1f, d2, k =>
            {
                var goal = MainPlayer.Instance.transform.position + cameraVariation.offset;
                transform.position = Vector3.Lerp(start, goal, k);
            }).SetDelay(1.4f).SetEase(Ease.InOutSine).SetTarget(transform).OnComplete(() =>
            {
                paning = false;
                IdleChefEventController.cameraPanComplete?.Invoke();
            });
        });
        
    }

    void OnMouseDown()
    {
        if(Input.GetMouseButtonDown(0) && ray && !EventSystem.current.currentSelectedGameObject)
        {
            Ray ray = camera.ScreenPointToRay (Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast (ray, out hit, Mathf.Infinity, layer)) 
            {
                panel.SetActive(true);
            }
        }
    }
    

    public void ChangeCamera(int i)
    {
        cameraVariation = cameraVariations[i];
    }
    
}

[Serializable]
public class CameraVariation
{
    public Vector3 offset;
    public Vector3 rotationOffset;
    public bool lookAt;
}

}