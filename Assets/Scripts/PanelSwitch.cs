using System.Collections;
using UnityEngine;

public class PanelSwitch : MonoBehaviour
{
    public string switchName = "Generator";
    public Transform lever;                                   // pivot should sit at the lever's base
    public Vector3 offEuler = new Vector3(-30, 0, 0);
    public Vector3 onEuler = new Vector3(30, 0, 0);
    public Renderer lamp;                                     // this switch's indicator light
    public float flipTime = 0.15f;

    public bool IsOn { get; private set; }

    public static readonly Color OffColour = new Color(0.25f, 0.03f, 0.03f);
    public static readonly Color OnColour = new Color(0.1f, 1f, 0.3f);
    public static readonly Color WrongColour = new Color(1f, 0.1f, 0.1f);

    void Start()
    {
        if (lever) lever.localRotation = Quaternion.Euler(offEuler);
        SetLamp(lamp, OffColour, 0f);
    }

    public void TurnOn()
    {
        IsOn = true;
        Flip(onEuler);
        SetLamp(lamp, OnColour, 3f);
    }

    public void ShowWrong()
    {          // lever goes up but the lamp flashes red
        Flip(onEuler);
        SetLamp(lamp, WrongColour, 3f);
    }

    public void TurnOff()
    {
        IsOn = false;
        Flip(offEuler);
        SetLamp(lamp, OffColour, 0f);
    }

    void Flip(Vector3 euler)
    {
        if (!lever) return;
        StopAllCoroutines();
        StartCoroutine(FlipRoutine(Quaternion.Euler(euler)));
    }

    IEnumerator FlipRoutine(Quaternion target)
    {
        Quaternion start = lever.localRotation;
        for (float t = 0; t < 1; t += Time.deltaTime / flipTime)
        {
            lever.localRotation = Quaternion.Slerp(start, target, t);
            yield return null;
        }
        lever.localRotation = target;
    }

    public static void SetLamp(Renderer r, Color c, float emission)
    {
        if (!r) return;
        var m = r.material;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * emission);
        }
    }
}