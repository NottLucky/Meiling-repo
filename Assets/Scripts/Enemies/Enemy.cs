using Assets.Scripts;
using UnityEngine;

public abstract class Enemy : Entity
{
    public float health;
    public abstract float speed { get; }
    public abstract Spellcard[] spellbook { get; }
    public abstract float[] spellCooldown { get; }
    public abstract int bookSize { get; }
    public abstract UnityEngine.Color color { get; }
    public int selectedCard = 0;

    public void Shoot()
    {
        Spellcard spellcard = spellbook[selectedCard];
        if (spellcard == null)
        {
            Debug.Log("No tienes una carta en esa posición");
            return;
        }
        if (Time.time < spellCooldown[selectedCard]) { return; }
        FireContext fireContext = new FireContext(this, transform.position, transform.rotation, color);
        spellcard.Lanzar(fireContext);
        spellCooldown[selectedCard] = Time.time + spellcard.cooldown;
    }
}
