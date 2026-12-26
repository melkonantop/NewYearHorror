using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    private Light flashlight;

    void Start()
    {
        GameObject lamp = new GameObject("Handheld Flashlight");
        lamp.transform.SetParent(transform);
        lamp.transform.localPosition = new Vector3(0.18f, -0.12f, 0.35f);
        lamp.transform.localRotation = Quaternion.identity;
        flashlight = lamp.AddComponent<Light>();
        flashlight.type = LightType.Spot;
        flashlight.range = 18f;
        flashlight.spotAngle = 58f;
        flashlight.intensity = 3.2f;
        flashlight.color = new Color(0.82f, 0.9f, 1f);
        flashlight.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && flashlight != null)
            flashlight.enabled = !flashlight.enabled;
    }
}
