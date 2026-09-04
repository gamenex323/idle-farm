using IdleChef;
using System;
using DG.Tweening;
using UnityEngine;

namespace IdleChef
{


public class RoomDoors : MonoBehaviour
{

    [SerializeField] private Transform rightDoor, leftDoor;

    [SerializeField] private float rightDoorRotation, leftDoorRotation;

    private float rightDoorDefaultRotation, leftDoorDefaultRotation;

    private void Start()
    {
        if(rightDoor) rightDoorDefaultRotation = rightDoor.localEulerAngles.y;
        if(leftDoor) leftDoorDefaultRotation = leftDoor.localEulerAngles.y;
    }

    void OpenDoor()
    {
        if (rightDoor)
        {
            rightDoor.DOLocalRotate(
                    new Vector3(rightDoor.localEulerAngles.x, rightDoorRotation, rightDoor.localEulerAngles.z), .25f)
                .SetEase(Ease.OutBack);
        }
        if(leftDoor){
            leftDoor.DOLocalRotate(new Vector3(leftDoor.localEulerAngles.x, leftDoorRotation, leftDoor.localEulerAngles.z),
            .25f).SetEase(Ease.OutBack);}
    }

    void CloseDoor()
    {
        if (rightDoor)
        {
            rightDoor.DOLocalRotate(new Vector3(rightDoor.localEulerAngles.x, rightDoorDefaultRotation, rightDoor.localEulerAngles.z), .25f).SetEase(Ease.OutBack);
        }
        if(leftDoor){
            leftDoor.DOLocalRotate(
                new Vector3(leftDoor.localEulerAngles.x, leftDoorDefaultRotation, leftDoor.localEulerAngles.z), .25f)
            .SetEase(Ease.OutBack);}
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OpenDoor();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CloseDoor();
        }
    }
}

}