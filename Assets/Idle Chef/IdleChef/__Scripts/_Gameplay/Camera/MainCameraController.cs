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
    }


    private void Update()
    {
        OnMouseDown();
    }

    private void LateUpdate()
    {
        if (target == null || paning)
            return;

       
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