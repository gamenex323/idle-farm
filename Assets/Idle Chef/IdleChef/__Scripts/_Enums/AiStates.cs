namespace IdleChef
{
    
public class AiStates
{
    public enum CustomerAiStates
    {
        Spawned ,MovingToPurchase, MovingToCashPay, CheckOut
    }
    
    public enum ShelverStates
    {
        Idle, Collecting, Deploying
    }
    
    public enum BearStates
    {
        Idle, Collecting
    }
}
}