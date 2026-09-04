//Copyright © 2024 Hub Reactors. All rights reserved.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace IdleChef
{
    public class PlantManager : SingletonBase<PlantManager>
    {
       [SerializeField] List<Plant> plants = new List<Plant>();
       [SerializeField] private List<PlantEffect> effects = new List<PlantEffect>();
       [SerializeField] private List<Kitchen> kitchens = new List<Kitchen>();

       public void AddPlant(Plant p)
       {
           plants.Add(p);
       }
       
       public Plant FindNearestPlant(Transform referencePoint)
       {
           Plant nearestObject = null;
           float minDistanceSqr = Mathf.Infinity;

           foreach (Plant obj in plants)
           {
               if (obj == null) continue; 

               Vector3 direction = obj.transform.position - referencePoint.position;
               float distanceSqr = direction.sqrMagnitude;

               if (Vector3.Distance(obj.transform.position, referencePoint.position) < 2.5f)
               {
                   if (distanceSqr < minDistanceSqr && !obj.growing)
                   {
                       nearestObject = obj;
                       minDistanceSqr = distanceSqr;
                   }
               }
           }
           
           return nearestObject;
       }

       public Kitchen GetKitchen(ItemsNames kitchenType)
       {
           var requiredKitchens = kitchens.Where(x => x.stackItemNames == kitchenType).ToList();
           int rand = Random.Range(0, requiredKitchens.Count);
           return requiredKitchens[rand];
       }


       public Plant GetRandomPlant()
       {
           int randNumber = Random.Range(0, plants.Count);
           var requiredKitchens = kitchens.Where(x => x.stackItemNames == plants[randNumber].plantType).ToList();
           if (requiredKitchens.Count > 0)
               return plants[randNumber];
           else
               return plants[0];
       }

       public void PlayEffect(string name)
       {
           effects.FirstOrDefault(x => x.name == name)?.effect.Explode(MainPlayer.Instance.transform);
       }


       public void AddKitchen(Kitchen k)
       {
           kitchens.Add(k);
       }
    }
}

[Serializable]
public class PlantEffect
{
    public string name;
    public PlantCuttingEffect effect;
}