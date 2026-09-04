using System;
using UnityEngine.UI;

namespace IdleChef
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class MiniGameItems : SingletonBase<MiniGameItems>
    {
        [SerializeField] private List<Items> items = new List<Items>();

        [SerializeField] private List<Sprite> itemsSprites = new List<Sprite>();

        [SerializeField] private GameObject finalPanel;

        [SerializeField] private Button collectButton;

        [SerializeField] private int score;
        [SerializeField] private float prize;
        [SerializeField] private Text prizeText;
        [SerializeField] private Text scoreText;

        public float itemDropSpeed;

        public bool gameOver;
        
        public int Score
        {
            get => score;
            set
            {
                score = value;
                scoreText.text = score.ToString();
            }
        }

        private void OnEnable()
        {
            IdleChefEventController.OnGameOver += OnGameOver;
        }

        private void OnDisable()
        {
            IdleChefEventController.OnGameOver -= OnGameOver;
        }

        void Start()
        {
            InitPool();
            
            collectButton.onClick.AddListener(OnClickCollect);
        }

        private void Update()
        {
            itemDropSpeed += .15f * Time.deltaTime;
        }

        void InitPool()
        {
            for (int i = 0; i < items.Count; i++)
            {
                for (int j = 0; j < items[i].poolSize; j++)
                {
                    items[i].pool.Add(Instantiate(items[i].item, transform));
                }
            }
        }

        public GameObject GetItem()
        {
            int rand = Random.Range(0, items.Count);
            for (int i = 0; i < items[rand].pool.Count; i++)
            {
                if (!items[rand].pool[i].activeSelf)
                {
                    return items[rand].pool[i];
                }
            }

            return null;
        }

        public Sprite GetIcon()
        {
            return itemsSprites[Random.Range(0, itemsSprites.Count)];
        }
        
        void OnGameOver()
        {
            gameOver = true;
            
            finalPanel.SetActive(true);

            prize = score * 5f;
            prizeText.text = prize.ToString("F0");
            
            GetBackAllObjects();
        }

        void GetBackAllObjects()
        {
            for (int i = 0; i < items.Count; i++)
            {
                for (int j = 0; j < items[i].pool.Count; j++)
                {
                    items[i].pool[j].gameObject.SetActive(false);
                }
            }
        }

        void OnClickCollect()
        {
            gameOver = false;
            finalPanel.SetActive(false);
            
            Score = 0;
            
            EconomyManager.Instance.AddCash(prize);
        }
    }
    

    [System.Serializable]
    public class Items
    {
        public GameObject item;
        public List<GameObject> pool;
        public float poolSize;
    }
}