using UnityEngine;

//Pauses the action queue. Enemy moves queue one of these between effects.
public class WaitGA : GameAction
{
    public float Duration { get; private set; }

    public WaitGA(float duration)
    {
        Duration = duration;
    }
}
