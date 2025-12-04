using UnityEngine;
using TMPro;

public class TiltGravity : MonoBehaviour
{
    public float g = 9.81f, gain = 1.5f, smooth = 0.1f;
    public TMP_Text txtState;
    Vector3 accSmooth;

    void Start()
    {
        Application.targetFrameRate = 60;
        accSmooth = Vector3.zero;

        if (!SystemInfo.supportsAccelerometer)
        {
            Debug.LogWarning("No accelerometer detected. Using keyboard arrows...");
        }
    }

    void Update()
    {
        Vector3 acc = SystemInfo.supportsAccelerometer
            ? Input.acceleration
            : new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        accSmooth = Vector3.Lerp(accSmooth, acc, 1f - Mathf.Exp(-smooth * Time.deltaTime));

        Vector3 gVec = new Vector3(accSmooth.x, 0, accSmooth.z) * g * gain;
        Physics.gravity = new Vector3(gVec.x, -g, gVec.z);
    }

    public void SetState(string s)
    {
        if (txtState)
            txtState.text = s;
    }
}

