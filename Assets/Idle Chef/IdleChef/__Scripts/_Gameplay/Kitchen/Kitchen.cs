using UnityEngine;
using UnityEngine.UI;


namespace IdleChef
{
    public class Kitchen : StackHandler
    {
        [SerializeField] private GameObject ingrediants;

        [SerializeField] private AnimationsControlls animationsControlls;

        [SerializeField] private float productionTime, currentTime;
        
        [SerializeField] private StoreRack storeRack;
        
        public Transform harvesterPoint;
        
        [SerializeField] private AudioSource kitchen;

        [SerializeField] private Image fillBar;

        [SerializeField] private GameObject canvas, itemCanvas;

        [SerializeField] private ParticleSystem particleSystem;

        [SerializeField] private int count;
        
        [SerializeField] bool newKitchen;
        [SerializeField] private GameEnums.DishType _dishType;
        [SerializeField] private GameObject material;

        private bool lowAtItem;

        public float ProductionTime
        {
            get => productionTime;
            set => productionTime = value;
        }

        private void OnEnable()
        {
            if (newKitchen)
            {
                IdleChefEventController.AddItemInKitchen += OnUpgradeDish;
            }
        }

        private void OnDisable()
        {
            if (newKitchen)
            {
                IdleChefEventController.AddItemInKitchen -= OnUpgradeDish;
            }
        }

        void Start()
        {
            ingrediants.SetActive(true);
            PlantManager.Instance.AddKitchen(this);
        }
        
        void Update()
        {
            if(lowAtItem)
                return;
            
            if (CurrentStackCount > 0 && storeRack.HasSpace())
            {
                if(!canvas.activeSelf)
                    canvas.SetActive(true);
                
                currentTime += Time.deltaTime;
                
                ControlFill();
                
                if (currentTime >= productionTime)
                {
                    if (!lowAtItem)
                    {
                        RemoveStack(stackItemNames);
                        storeRack.AddStack();
                        animationsControlls.SetTrigger("coock");
                        count++;
                        if(SoundsHandler.Instance.Sfx) kitchen.Play();
                    }
                    
                    if (itemCanvas && count % 20 == 0)
                    {
                        itemCanvas.SetActive(true);
                        material.SetActive(false);
                        canvas.SetActive(false);
                        IdleChefEventController.OnLowItem?.Invoke();
                        IdleChefEventController.PlayAlarm?.Invoke($"Add Item From Kitchen");
                        lowAtItem = true;
                    }
                    
                    currentTime = 0;
                }
            }
            else
            {
                if(canvas.activeSelf)
                    canvas.SetActive(false);
            }
        }


        void ControlFill()
        {
            fillBar.fillAmount =  currentTime / productionTime;
        }

        public void UpgradeMaxStackCount()
        {
            storeRack.SetMaxStack(storeRack.CurrentStackCount + 5);
            SetMaxStack(CurrentStackCount + 10);
            productionTime -= .25f;
            if(particleSystem) particleSystem.Play();
        }

        public void AddItems()
        {
            itemCanvas.SetActive(false);
            material.SetActive(true);
            lowAtItem = false;
            count = 0;
        }

        void OnUpgradeDish(GameEnums.DishType type)
        {
            if (_dishType == type)
            {
                AddItems();
            }
        }
        
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                
            }
        }
    }
}
