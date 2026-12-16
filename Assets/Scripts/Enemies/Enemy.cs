using Assets.Scripts;
using UnityEngine;

public abstract class Enemy : Entity {
    protected Character character;

    public override void Start()
    {
        InitStats();
        InitSpells();
        character = FindFirstObjectByType<Character>();
    }
}
