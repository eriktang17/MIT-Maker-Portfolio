public interface IDamageable
{
    /// <summary>
    /// Called when an object takes damage.
    /// </summary>
    /// <param name="amount">How much damage to apply.</param>
    /// <param name="knockback">Impulse to apply (can be Vector2.zero).</param>
    /// <param name="sourcePos">World position the hit came from.</param>
    void TakeDamage(int amount, UnityEngine.Vector2 hitDirection, float knockbackStrength, UnityEngine.Vector2 sourcePos);
}