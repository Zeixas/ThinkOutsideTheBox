using UnityEngine;

public class JoseAnimationEvents : MonoBehaviour
{
    public CatLeapTrap catToTrigger; 

    public void TriggerCatPounce()
    {
        if (catToTrigger != null)
        {
            catToTrigger.ExternalTriggerLeap();
        }
    }
}