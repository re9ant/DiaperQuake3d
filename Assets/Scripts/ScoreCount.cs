using System.Collections.Generic;
using UnityEngine;

public class ScoreCount : MonoBehaviour
{
    [SerializeField] bool slowObjs = true;
    public static List<GameObject> objectsInside = new List<GameObject>();

    private void OnTriggerEnter(Collider other)
    {
        if (!slowObjs && !objectsInside.Contains(other.gameObject))
            objectsInside.Add(other.gameObject);

        if (slowObjs && other.GetComponent<Rigidbody>() != null)
            other.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!slowObjs && objectsInside.Contains(other.gameObject))
            objectsInside.Remove(other.gameObject);
    }
}
