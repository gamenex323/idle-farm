namespace IdleChef
{
using IdleChef;
using System.Collections.Generic;
[System.Serializable]
public class CustomerQueueHandler
{
    public Queue<GameCustomer> customers = new Queue<GameCustomer>();
    
    public void AddCustomer(GameCustomer c)
    {
        customers.Enqueue(c);
    }

    public void RemoveCustomer()
    {
        customers.Dequeue();
    }
}

}