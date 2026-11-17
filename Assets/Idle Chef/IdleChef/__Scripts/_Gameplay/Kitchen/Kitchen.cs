using DG.Tweening;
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
                    
                    if (itemCanvas && ABTestConfig.KitchenRefillEvery > 0 && count % ABTestConfig.KitchenRefillEvery == 0) // [ABTest] AB_KitchenRefillEvery (default 20, 0 = never)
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
            else if (ABTestConfig.NewGameplay && CurrentStackCount > 0 && !storeRack.HasSpace())
            {
                // [Waste] the table is full: keep cooking and let the extra dishes fall off -> food is wasted
                if(!canvas.activeSelf)
                    canvas.SetActive(true);
                currentTime += Time.deltaTime;
                ControlFill();
                if (currentTime >= productionTime)
                {
                    currentTime = 0;
                    RemoveStack(stackItemNames);
                    animationsControlls.SetTrigger("coock");
                    DropWastedDish();
                }
            }
            else
            {
                if(canvas.activeSelf)
                    canvas.SetActive(false);
            }
        }

        float _wasteHintAt;

        void DropWastedDish()
        {
            var name = storeRack.stackItemNames;
            Vector3 from = storeRack.CurrentStackCount > 0 ? storeRack.GetLastChildPosition() + Vector3.up * .25f
                                                          : storeRack.transform.position + Vector3.up;
            var go = PoolingManager.Instance.Spawn(name, from, Random.rotation);
            if (!go) return;
            go.transform.SetParent(null, true);
            go.SetActive(true);
            var t = go.transform;
            t.DOKill();
            Vector3 side = Random.insideUnitSphere; side.y = 0;
            if (side.sqrMagnitude < .01f) side = Vector3.right;
            Vector3 land = from + side.normalized * Random.Range(.9f, 1.4f);
            land.y = transform.position.y + .05f;
            var scale = t.localScale;
            DOTween.Sequence().SetLink(go)
                .Append(t.DOJump(land, .7f, 1, .55f).SetEase(Ease.Linear))
                .Join(t.DORotate(new Vector3(Random.Range(-200f, 200f), Random.Range(-180f, 180f), Random.Range(90f, 200f)), .55f, RotateMode.FastBeyond360))
                .Append(t.DOJump(land + side.normalized * .25f, .15f, 1, .2f))
                .AppendInterval(.9f)
                .Append(t.DOScale(Vector3.zero, .3f).SetEase(Ease.InBack))
                .OnComplete(() =>
                {
                    t.localScale = scale;
                    PoolingManager.Instance.DeSpawn(name, go);
                });
            if (Time.time > _wasteHintAt)
            {
                _wasteHintAt = Time.time + 25f;
                IdleChefEventController.PlayAlarm?.Invoke("Table is full! Food is going to waste");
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
