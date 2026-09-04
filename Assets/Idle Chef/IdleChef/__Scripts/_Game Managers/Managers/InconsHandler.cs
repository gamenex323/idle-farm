using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace IdleChef
{ 
    public class InconsHandler : SingletonBase<InconsHandler>
{
    [SerializeField] List<IconsWrapper> iconsWrappers = new List<IconsWrapper>();
    
    #region Controls

    public Sprite GetSprite(string spriteNames)
    {
        return iconsWrappers.FirstOrDefault(x => x.iconName == spriteNames)?.icon;
    }

    #endregion
}

[Serializable]
public class IconsWrapper
{
    public string iconName;
    public Sprite icon;
}

}