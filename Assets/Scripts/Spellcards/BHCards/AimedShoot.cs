using Assets.Scripts;
using UnityEngine;

[CreateAssetMenu(fileName = "AimedShoot", menuName = "Scriptable Objects/AimedShoot")]
public class AimedShoot : SpellcardBHGenerica
{
    public override string nombre => "Aimed Shoot";
    public override float cooldown => 3f;
    public override float chargetime => 0;
    public override float vel => 20;
    public override float dam => 1;
    public override float giro => 0;

    public override void Lanzar(FireContext fire)
    {
        Vector3 direccion = (fire.posicionObjetivo - fire.posicionInicial).normalized;
        Quaternion objetivo = Quaternion.LookRotation(direccion);
        fire.dueno.transform.rotation = objetivo;
        Bala.Crear(PrefabBala, fire.posicionInicial, fire.dueno.transform.rotation, vel, dam, giro, fire.color, fire.dueno);
    }
}
