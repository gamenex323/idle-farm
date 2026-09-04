using System;
using IdleChef;
using UnityEngine;

public class SwerveController : MonoBehaviour
{
    public float moveSpeed;
    public float swerveSpeed = 0.5f;
    public float boundaryX = 3.5f;         

    private float lastMousePositionX;

    [SerializeField] private Vector3 swervePosition;
    
    Vector3 LocalPosition => transform.localPosition;

    private void Start()
    {
        Input.multiTouchEnabled = false;
        
        swervePosition = transform.localPosition;
    }

    void Update()
    {
        HandleSwerve();
        ClampPosition();
    }
    
    void HandleSwerve()
    {
        if(MiniGameItems.Instance.gameOver)
            return;
        
        if (Input.GetMouseButtonDown(0)) 
        {
            lastMousePositionX = Input.mousePosition.x; 
        }
        
        else if (Input.GetMouseButton(0)) 
        {
            float mouseDeltaX = Input.mousePosition.x - lastMousePositionX;
            float swerveAmount = mouseDeltaX * swerveSpeed * Time.deltaTime;

            swervePosition.x += swerveAmount;
            
            transform.localPosition = Vector3.MoveTowards(LocalPosition, swervePosition, Time.deltaTime * moveSpeed);
            
            lastMousePositionX = Input.mousePosition.x; 
        }
    }

    
    void ClampPosition()
    {
        Vector3 clampedPosition = transform.localPosition;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, -boundaryX, boundaryX);
        transform.localPosition = clampedPosition;
    }
}
