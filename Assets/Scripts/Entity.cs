using Assets.Scripts;
using UnityEngine;

public abstract class Entity : MonoBehaviour {
    public float health;
    public float speed;
    public float floatSpeed;
    public Spellcard[] spellbook;
    public float[] spellCooldown;
    public int bookSize;
    public Color color;
    public int selectedCard = 0;
    public Vector3 objetivo;
    public virtual void OnReceivedShot(Bala bala)
    {
        if (bala == null || bala.owner == this) { return; }
        health -= bala.damage;
        Destroy(bala.gameObject);
        if (health <= 0 ) Die();
    }

    public virtual void Die() { 
        Destroy(gameObject);
    }

    public virtual void Start()
    {
        InitStats();
        InitSpells();
    }
    protected abstract void InitStats();
    protected virtual void InitSpells()
    {
        spellbook = new Spellcard[bookSize];
        spellCooldown = new float[bookSize];
        AddSpells();
    }
    protected abstract void AddSpells();

    public virtual void Shoot()
    {
        Spellcard spellcard = spellbook[selectedCard];
        if (spellcard == null)
        {
            Debug.Log("No tienes una carta en esa posición");
            return;
        }
        if (Time.time < spellCooldown[selectedCard]) { return; }
        FireContext fireContext = new FireContext(this, transform.position, transform.rotation, color, objetivo);
        spellcard.Lanzar(fireContext);
        spellCooldown[selectedCard] = Time.time + spellcard.cooldown;
    }
}
