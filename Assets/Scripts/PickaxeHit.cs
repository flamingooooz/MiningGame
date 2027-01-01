using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PickaxeHit : MonoBehaviour
{
    private enum State { Idle, Charging, Swinging, Returning }
    private State state = State.Idle;

    public float hold;
    public float maxChargeTime = 3f;
    public float minChargeTime = 1f;
    public float midChargeTime = 2f;
    public float damage;
    public Image chargeBar;

    public float minDamage = 1f;
    public float midDamage = 2f;
    public float maxDamage = 5f;

    public Vector3 chargeAngle;
    public Vector3 hitAngle;
    private Quaternion restRotation;
    public float swingSpeed = 600f;
    public float returnSpeed = 600f;

    public Transform cam;
    public float range;
    public LayerMask mineableLayers;
    RaycastHit hit;

    private Rock rock;

    private void Start()
    {
        restRotation = transform.localRotation;

    }


    private void Update()
    {

        float t = Mathf.InverseLerp(minChargeTime, maxChargeTime, hold);


        if (state == State.Charging)
        {
            hold += Time.deltaTime;
            hold = Mathf.Min(hold, maxChargeTime);
            Debug.Log("hold: " + hold);
            transform.localRotation = Quaternion.Lerp(restRotation, Quaternion.Euler(chargeAngle), t);
        }

        if (state == State.Swinging)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                Quaternion.Euler(hitAngle),
                swingSpeed * Time.deltaTime);

            if (Quaternion.Angle(transform.localRotation, Quaternion.Euler(hitAngle)) < 1f)
            {
                performHit();
                state = State.Returning;
            }
        }
        if (state == State.Returning)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation, (restRotation),
                returnSpeed * Time.deltaTime);
            if (Quaternion.Angle(transform.localRotation, restRotation) < 1f)
            {
                state = State.Idle;
            }
        }

        if (state == State.Charging)
        {
            chargeBar.fillAmount = hold / maxChargeTime;
            Audiomanager.Instance.PlayCharge();
        }
        else
        {
            chargeBar.fillAmount = 0f;
        }


    }

    public void OnHoldAttack(InputAction.CallbackContext context)
    {
        if (SellNpc.MenuOpen && state == State.Idle) return;

        if (context.started)
        {
            if (state == State.Idle)
            {
                state = State.Charging;
                hold = 0f;
            }
        }



        if (context.canceled)
        {
            Audiomanager.Instance.StopCharge();

            if (hold >= midChargeTime)
            {

                damage = maxDamage;
                Debug.Log("Damage: " + damage);
            }

            else if (hold >= minChargeTime)
            {

                damage = midDamage;
                Debug.Log("Damage: " + damage);
            }

            else if (hold <= minChargeTime)
            {

                damage = minDamage;
                Debug.Log("Damage: " + damage);
            }



            if (state == State.Charging)
            {
                state = State.Swinging;
            }
        }
    }

    public void performHit()
    {
        Debug.DrawRay(cam.position, cam.forward * range, Color.red, 2f);

        if (!Physics.Raycast(cam.position, cam.forward, out hit, range, mineableLayers))
        {
            Debug.Log("Raycast ei osunut mihinkään. range = " + range);
            return;
        }

        Debug.Log("Osuttiin: " + hit.collider.name);
        Rock rock = hit.collider.GetComponentInParent<Rock>();

        if (rock == null)
        {
            return;
        }

        rock.TakeDamage(damage * GetComponent<PickaxeUpgrade>().Multiplier);
    }
}

    



