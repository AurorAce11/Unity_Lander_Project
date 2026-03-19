using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{
    public event EventHandler OnUpForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnLeftForce;

    private Rigidbody2D landerRigidbody2D;

    [Header("Fuel Settings")]
    [SerializeField] private float fuelAmount = 10f;
    [SerializeField] private float maxFuel = 10f; // «·ﬁÌ„… «·ﬁ’ÊÏ ··ÊﬁÊœ
    [SerializeField] private float fuelConsumptionRate = 1f;

    private void Awake()
    {
        landerRigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (Keyboard.current == null) return;

        // --- ‘—ÿ «·ÊﬁÊœ «·Õ—ˆÃ ---
        if (fuelAmount <= 0f)
        {
            fuelAmount = 0f;
            return;
        }

        // 1. «·œ›⁄ ··√⁄·Ï
        if (Keyboard.current.upArrowKey.isPressed)
        {
            float force = 700f;
            landerRigidbody2D.AddForce(transform.up * force * 5 * Time.deltaTime);
            ConsumeFuel();
            OnUpForce?.Invoke(this, EventArgs.Empty);
        }

        // 2. «·œÊ—«‰ ÃÂ… «·Ì”«—
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            float turnSpeed = 100f;
            landerRigidbody2D.AddTorque(turnSpeed * Time.deltaTime);
            ConsumeFuel();
            OnLeftForce?.Invoke(this, EventArgs.Empty);
        }

        // 3. «·œÊ—«‰ ÃÂ… «·Ì„Ì‰
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            float turnSpeed = -100f;
            landerRigidbody2D.AddTorque(turnSpeed * Time.deltaTime);
            ConsumeFuel();
            OnRightForce?.Invoke(this, EventArgs.Empty);
        }
    }

    private void ConsumeFuel()
    {
        fuelAmount -= fuelConsumptionRate * Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (!collision2D.gameObject.TryGetComponent(out LandingPad landingPad))
        {
            Debug.Log("Crashed on the Terrain!");
            return;
        }

        float softLandingVelocityMagnitude = 4f;
        float relativeVelocityMagnitude = collision2D.relativeVelocity.magnitude;
        if (relativeVelocityMagnitude > softLandingVelocityMagnitude)
        {
            Debug.Log("Landed too hard!");
            return;
        }

        float dotvector = Vector2.Dot(Vector2.up, transform.up);
        if (dotvector < 0.90f)
        {
            Debug.Log("Landed at a bad angle!");
            return;
        }

        float maxScore = 100f;
        float landingAngleScore = maxScore - Mathf.Abs(dotvector - 1) * 10 * maxScore;
        float landingspeedScore = (softLandingVelocityMagnitude - relativeVelocityMagnitude) / softLandingVelocityMagnitude * maxScore;

        int finalScore = Mathf.RoundToInt((Mathf.Max(0, landingAngleScore) + Mathf.Max(0, landingspeedScore)) * landingPad.GetScoreMultiplier());
        Debug.Log("Landed successfully! Final Score: " + finalScore);
    }

    public float GetFuelNormalized()
    {
        return fuelAmount / maxFuel;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //  „  ’ÕÌÕ «·”ÿ— √œ‰«Â »«” Œœ«„ 'collision'
        if (collision.gameObject.TryGetComponent(out FuelPickup fuelpickup))
        {
            float addFuelAmount = 5f; // ﬂ„Ì… «·ÊﬁÊœ «·„÷«›… „‰ «·“Ã«Ã…
            fuelAmount += addFuelAmount;

            // ·÷„«‰ ⁄œ„  Ã«Ê“ «·Õœ «·√ﬁ’Ï
            if (fuelAmount > maxFuel) fuelAmount = maxFuel;

            Debug.Log("Fuel Collected! Current Fuel: " + fuelAmount);

            // «” œ⁄«¡ œ«·… «· œ„Ì— „‰ ”ﬂ—Ì»  «·ÊﬁÊœ
            fuelpickup.DestroySelf();
        }
    }
}