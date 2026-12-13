using UnityEngine;

public class SGEnemy : Enemy
{
    public override float health => throw new System.NotImplementedException();

    public override float speed => throw new System.NotImplementedException();

    public override Spellcard[] spellbook => throw new System.NotImplementedException();

    public override float[] spellCooldown => throw new System.NotImplementedException();

    public override int bookSize => throw new System.NotImplementedException();

    public override Color color => Color.HSVToRGB(0, 55, 100);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
