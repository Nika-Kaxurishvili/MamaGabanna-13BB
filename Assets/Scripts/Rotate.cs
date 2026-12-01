using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public static List<Transform> spikes = new List<Transform>();
    public float speed = 180f;

    void Update()
    {
        float angle = speed * Time.deltaTime;

        foreach (Transform spike in spikes)
        {
            spike.Rotate(0, 0, angle);
        }
    }
}