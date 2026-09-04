using System.Collections;
using UnityEngine;
using UnityEngine.AI;


namespace IdleChef
{
    public class CropsHarvester : StackHandler
    {
        public enum HarvesterStates
        {
            Cutting, Dropping
        }

        public HarvesterStates states;
        
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private Transform destination;
        [SerializeField] private Plant plant;

        [SerializeField] private Kitchen kitchen;

        [SerializeField] private Animator animationController;

        [SerializeField] private Plant nearPlant;

        [SerializeField] private ItemsNames itemsNames;

        [SerializeField] private GameObject axe;

        [SerializeField] private GameObject hiringPanel;

        [SerializeField] private GameObject highlightArea;

        [SerializeField] private bool activated;
        
        [SerializeField] private bool inWork;
        [SerializeField] private float distance;

        [SerializeField] private int id;

        [SerializeField] private CharactersUpgrades charactersUpgrades;

        private void OnEnable()
        {
            IdleChefEventController.OnHarvesterHire += OnActivate;
            onStackAdd += OnStackAdd;
            onStackRemove += OnStackRemove;
            charactersUpgrades.onUpgrade += UpgradeValue;

        }


        private void OnDisable()
        {
            IdleChefEventController.OnHarvesterHire -= OnActivate;
            onStackAdd -= OnStackAdd;
            onStackRemove -= OnStackRemove;
            charactersUpgrades.onUpgrade -= UpgradeValue;
        }

        void Start()
        {
            if (IdleChefGameData.GetInt("HarvesterUnlocked" + id) > 0)
            {
                OnActivate(id);
            }
            
            
            UpgradeValue();
        }
        
        void Update()
        {
            if(!activated)
                return;
            
            if(inWork)
                return;
            
            Movement();
            OnStop();
        }
        
        


        void GetPlantAndKitchen()
        {
            if (activated)
            {
                states = HarvesterStates.Cutting;
                //plant = PlantManager.Instance.GetRandomPlant();
                kitchen = PlantManager.Instance.GetKitchen(plant.plantType);
                destination = plant.transform;
                agent.SetDestination(destination.position);
                animationController.SetBool("walk", true);
                itemsNames = plant.plantType;
                inWork = false;
            }
        }

        public void Movement()
        {
            if (destination)
            {
                agent.SetDestination(destination.position);
            }
        }

        public void OnStop()
        {

            if (destination)
            {
                distance = Vector3.Distance(transform.position, destination.position);
            }
            
            if (IsStopped())
            {
                inWork = true;
                
                animationController.SetBool("walk", false);
                
                switch (states)
                {
                    case HarvesterStates.Cutting:
                        GetNearestPlant();
                        break;
                    case HarvesterStates.Dropping:
                        DropItems();
                        break;
                }
                
            }
        }

        public bool IsStopped()
        {
            return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance && distance <= .3f;
        }
        
        void GetNearestPlant()
        {
            axe.SetActive(true);

            nearPlant = null;
        
            nearPlant = PlantManager.Instance.FindNearestPlant(transform);
            
            if (nearPlant)
            {
                animationController.SetBool("cut", true);
            }
            else
            {
                animationController.SetBool("cut", false);
            }
            
        }
        
        public void OnCutAnimationPlay()
        {
            nearPlant.OnCutPlant();
            
            SetStackItems(nearPlant.plantType, nearPlant.plantType);
            AddStack(nearPlant.transform.position, nearPlant.transform.eulerAngles);
            animationController.SetBool("cut", false);
            animationController.SetBool("walk", true);
            
        }

        void DropItems()
        {
            StartCoroutine(Drop());
        }


        IEnumerator Drop()
        {
            int stackCount = CurrentStackCount;
            for (int i = 0; i < stackCount; i++)
            {
                kitchen.AddStack();
                RemoveStack(itemsNames);
                yield return new WaitForSeconds(.15f);
            }
        }
        

        public void OnActivate(int id)
        {
            if (id == this.id)
            {
                activated = true;
                GetPlantAndKitchen();
                highlightArea.SetActive(false);
                IdleChefGameData.SetInt("HarvesterUnlocked" + id, 1);
            }
        }

        public void OnStackAdd()
        {
            if (CurrentStackCount >= MaxStackCount)
            {
                animationController.SetBool("cut", false);
                animationController.SetBool("walk", true);
                destination = kitchen.harvesterPoint;
                agent.SetDestination(destination.position);
                states = HarvesterStates.Dropping;
                axe.SetActive(false);
                inWork = false;
            }
            else
            {
                GetNearestPlant();
            }
        }

        public void OnStackRemove()
        {
            if (CurrentStackCount <= 0)
            {
                GetPlantAndKitchen();
                inWork = false;
            }
        }
        
        void UpgradeValue()
        {
            SetMaxStack(charactersUpgrades.GetCapacity() <= 0 ? 1 : charactersUpgrades.GetCapacity());
            agent.speed = charactersUpgrades.GetSpeed() <= 0 ? 2.85f : charactersUpgrades.GetSpeed();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if(!activated) hiringPanel.SetActive(true);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                hiringPanel.SetActive(false);
            }
        }
    }
}
