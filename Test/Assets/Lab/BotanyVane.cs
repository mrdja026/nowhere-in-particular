using UnityEngine;

// Wind response is visual only. Phase 2 has no water or power economy.
public sealed class BotanyVane : MonoBehaviour
{
    Lab lab;
    Vector3 axis;
    float degreesPerSecond;
    public void Setup(Lab owner,Vector3 localAxis,float speed)
    {
        lab=owner;
        axis=localAxis;
        degreesPerSecond=speed;
    }

    void Update()
    {
        if (!lab) return;
        float gust=1+.27f*Mathf.Sin(Time.time*.52f);
        transform.Rotate(axis,degreesPerSecond*gust*(.47f+lab.wind)*Time.deltaTime,Space.Self);
    }
}
