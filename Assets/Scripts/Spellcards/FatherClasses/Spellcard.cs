using Assets.Scripts;
using UnityEngine;

[CreateAssetMenu(fileName = "Spellcard", menuName = "Scriptable Objects/Spellcard")]
public abstract class Spellcard : ScriptableObject
{
    public abstract string nombre { get; }
    public abstract float cooldown { get; }
    public abstract float chargetime { get; }

    public abstract void Lanzar(FireContext fire);
}
