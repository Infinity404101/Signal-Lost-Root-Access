using System.Collections.Generic;
using UnityEngine;

public class SignalSource : MonoBehaviour
{
    [Tooltip("Max distance this source can be detected from")]
    public float radius = 25f;
    [Range(0f, 1f)] public float strength = 1f;

    public static readonly List<SignalSource> All = new List<SignalSource>();

    void OnEnable()  => All.Add(this);
    void OnDisable() => All.Remove(this);

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0.5f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}