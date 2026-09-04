using System;

namespace IdleChef
{
    using System.Collections;
    using UnityEngine;

    public class SpawnPoint : MonoBehaviour
    {
        [SerializeField] public float spawnTime;
        
        [SerializeField] private GameObject item;
        
        private void OnEnable()
        {
            SetSpawnTime();
            
            StartSpawning();
        }

        void SetSpawnTime()
        {
            int rand = Random.Range(1, 5);
            spawnTime = rand;
        }

        void StartSpawning()
        {
            StartCoroutine(SpawnItem());
        }

        IEnumerator SpawnItem()
        {
            yield return new WaitForSeconds(spawnTime);

            if (!MiniGameItems.Instance.gameOver)
            {
                item = MiniGameItems.Instance.GetItem();
                item.transform.position = transform.position;
                item.transform.SetParent(transform);
                item.SetActive(true);
            }
            StopAllCoroutines();
            
            SetSpawnTime();
            if (!MiniGameItems.Instance.gameOver)
            {
                StartCoroutine(SpawnItem());
            }
        }
    }

}