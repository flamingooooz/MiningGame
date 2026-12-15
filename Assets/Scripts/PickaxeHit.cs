using UnityEngine;
using UnityEngine.InputSystem;

public class PickaxeHit : MonoBehaviour
{
    [SerializeField] private Animator animator;

    // Cache parameter hashes for better performance
    private static readonly int IsChargingHash = Animator.StringToHash("IsCharging");
    private static readonly int HitHash = Animator.StringToHash("Hit");

    public void OnHoldAttack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            // Starts the charge/wind-up animation
            animator.SetBool(IsChargingHash, true);
        }
        else if (context.performed)
        {
            // Hold time reached: stop charging and play the hit animation
            animator.SetBool(IsChargingHash, false);
            animator.SetTrigger(HitHash);
            PerformHit();
        }
        else if (context.canceled)
        {
            // Released early: cancel the charge animation
            animator.SetBool(IsChargingHash, false);
        }
    }

    private void PerformHit()
    {
        // Trigger your hitbox, raycast, or sound effects here
    }
}


