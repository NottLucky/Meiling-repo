using Assets.Scripts;
using UnityEngine;

[CreateAssetMenu(fileName = "StandardShoot", menuName = "Scriptable Objects/StandardShoot")]
public class StandardShoot : SpellcardBHGenerica
{
    public override string nombre => "StandardShoot";
    public override float cooldown => 0.333f;
    public override float chargetime => 0;
    public override float vel => 20;
    public override float dam => 1;
    public override float giro => 0;
    public int c = 0;

    public override void Lanzar(FireContext fire)
    {
        Bala.Crear(PrefabBala, fire.posicionInicial, fire.rotation, vel, dam, giro, fire.color, fire.dueno);
        Debug.Log("Pium " + c);
        c++;
    }
}
