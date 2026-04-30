using UnityEngine;

public class LandingDetect : MonoBehaviour
{
    public float safeSpeed = 2f;

    private bool landed = false;

    void OnCollisionEnter(Collision collision)
    {
        if (landed) return;

        if (collision.gameObject.name == "moon")
        {
            float impact = collision.relativeVelocity.magnitude;

            if (impact <= safeSpeed)
            {
                Debug.Log("LANDED SUCCESSFULLY ✅");
            }
            else
            {
                Debug.Log("CRASH 💥");
            }

            landed = true;

            // STOP movement completely
            Time.timeScale = 0f;
        }
    }
}