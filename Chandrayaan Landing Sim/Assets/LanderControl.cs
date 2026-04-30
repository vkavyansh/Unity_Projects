using UnityEngine;

public class ChandrayaanSim : MonoBehaviour
{
    public Transform moon;

    float angle = 0f;
    float radius = 15f;

    int phase = 0;

    public float orbitSpeed = 15f;
    public float spiralSpeed = 0.5f;
    public float descendSpeed = 1f;

    float currentY = 5f;

    void Update()
    {
        angle += orbitSpeed * Time.deltaTime;

        // Phase control
        if (phase == 0)
        {
            if (radius <= 12f)
                phase = 1;
        }
        else if (phase == 1)
        {
            radius -= spiralSpeed * Time.deltaTime;

            currentY = Mathf.Lerp(5f, 1f, (15f - radius) / 10f);

            if (radius <= 4f)
                phase = 2;
        }
        else if (phase == 2)
        {
            currentY -= descendSpeed * Time.deltaTime;

            if (currentY <= 0.6f)
                currentY = 0.6f; // stop at surface
        }

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        transform.position = moon.position + new Vector3(x, currentY, z);

        // Slowly shrink radius in orbit phase too
        if (phase == 0)
            radius -= 0.2f * Time.deltaTime;
    }
}