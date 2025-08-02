using System.Threading;
using UnityEngine;

[System.Serializable]
public class timer
{
    private float time;
    private float nextTime;

    public timer(float time)
    {
        this.time = time;
    nextTime = 0;
    }

    public void startTimer()
    {
        nextTime = Time.time + this.time;
    }
    public bool isCountingDown()
    {
        return Time.time < this.nextTime;
    }
    public bool HasElapsed()
    {
        return Time.time >= nextTime;
    }
    public void resetTimer()
    {
        this.nextTime = 0;
    }
}
