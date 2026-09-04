
using IdleChef;
using Sirenix.OdinInspector;


public class MultiStackTesting : StackHandler
{
    [Button("AddStack")]
    public void Add()
    {
        AddStack();
    }


    [Button("Remove All Stack")]
    public void Remove()
    {
        RemoveAllStack();
    }
}
