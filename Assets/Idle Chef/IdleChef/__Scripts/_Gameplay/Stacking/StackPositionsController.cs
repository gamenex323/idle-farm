//Copyright © 2024 Hub Reactors. All rights reserved.
using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace IdleChef
{


public class StackPositionsController : MonoBehaviour
{
    #region Enums

    enum FormationType
    {
        Grid
    }

    [Space(10)]
    [SerializeField] private FormationType formationType;

    #endregion
    
    [Space(10)]
    [SerializeField] private Transform stackPoint;

    [Space(10)]
    [SerializeField] private int rows, columns;
   
    [Space(10)]
    [SerializeField] private float xSpacing, ySpacing, zSpacing, height;

    [Space(10)] [SerializeField] private float scale = 1;

    [Space(10)]
    [SerializeField] private Vector3 stackPosition;
    [SerializeField] private Vector3 stackObjectRotationRotation;

    [Space(10)] [SerializeField] private Vector3 stackObjectPositionOffset;
    
    [Space(10)]
    [SerializeField] private bool testMode;
    [SerializeField] private bool autoHeightAdjustment;
    
    [Space(10)]
    [SerializeField] private List<GridIndexes> gridIndexesList = new List<GridIndexes>();


    [SerializeField] private List<Transform> positions = new List<Transform>();

  
    

    bool playerStack;


    public Transform StackPoint => stackPoint;

    public Vector3 StackObjectRotationRotation => stackObjectRotationRotation;
    
    public bool listStack => positions.Count > 0;

    public float Scale
    {
        get => scale;
        set => scale = value;
    }

    public int Columns
    {
        get => columns;
        set => columns = value;
    }

    #region Unity

    private void Awake()
    {
        InitGridIndexes();
    }

    private void Start()
    {
        SetStackPosition();
        playerStack = GetComponent<MainPlayer>();
    }
    
    

    private void OnValidate()
    {
        if (!testMode)
            return;
        
        switch (formationType)
        {
            case FormationType.Grid:
                height = 0f;
                InitGridIndexes();
                ArrangeFormation();
                SetStackPosition();
                break;
        }
    }

    #endregion

    #region Controls

    void SetStackPosition()
    { 
        stackPoint.localPosition = stackPosition;
    }

    public void ArrangeFormation()
    {
        switch (formationType)
        {
            case FormationType.Grid:
                GridFormation();
                break;
        }
    }
    
    void GridFormation()
    {
        height = 0;
       
        int childCount = stackPoint.childCount;
        for (int count = 0; count < childCount; count++)
        {
            var child = stackPoint.GetChild(count);
            var target = DesiredPosition(count); // also advances the stack height
            // [StackAnim] items still flying in keep their tween; the rest slide into place instead of snapping
            if (DG.Tweening.DOTween.IsTweening(child)) continue;
            bool local = positions.Count == 0;
            var cur = local ? child.localPosition : child.position;
            if ((cur - target).sqrMagnitude > .0004f && (cur - target).sqrMagnitude < 4f)
            {
                if (local) DG.Tweening.ShortcutExtensions.DOLocalMove(child, target, .12f).SetEase(DG.Tweening.Ease.OutQuad);
                else DG.Tweening.ShortcutExtensions.DOMove(child, target, .12f).SetEase(DG.Tweening.Ease.OutQuad);
            }
            else if (local) child.localPosition = target;
            else child.position = target;
            child.localEulerAngles = stackObjectRotationRotation;
            child.localScale = scale * Vector3.one;
        }
    }
    
    public Vector3 DesiredPosition(int count)
    {
        int gridMagnitude = rows * columns;
        int squareIndex = count % gridMagnitude;
        Vector3 pos = Vector3.zero;
        if (positions.Count == 0)
        {
            pos = new Vector3(gridIndexesList[squareIndex].rowIndex * xSpacing + (stackObjectPositionOffset.x * height), !autoHeightAdjustment ? ySpacing * height : height,
                gridIndexesList[squareIndex].columnIndex * zSpacing + (stackObjectPositionOffset.z * height));
            if (!autoHeightAdjustment)
            {
                if (squareIndex == gridIndexesList.Count - 1)
                {
                    height++;
                } 
            }
            else
            {
                height += stackPoint.GetChild(count).GetComponent<PoolItem>().height;
            }
        }
        else
        {
            pos = positions[count].position;
        }
        
        return pos;
    }


    [ContextMenu("Create Grid")]
    public void InitGridIndexes()
    {
        gridIndexesList.Clear();

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                var indexes = new GridIndexes();
                indexes.rowIndex = i;
                indexes.columnIndex = j;
                gridIndexesList.Add(indexes);
            }
        }
    }

    public GameObject GetLastObjectFromStackPoint()
    {
        return stackPoint.GetChild(stackPoint.childCount - 1).gameObject;
    }
    
    #endregion
}

[Serializable]
public class GridIndexes
{
    [DisplayAsString] public int rowIndex, columnIndex;
}

}