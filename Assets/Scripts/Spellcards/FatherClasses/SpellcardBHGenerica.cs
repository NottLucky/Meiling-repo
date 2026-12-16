using UnityEngine;

[CreateAssetMenu(fileName = "SpellcardBHGenerica", menuName = "Scriptable Objects/SpellcardBHGenerica")]
public abstract class SpellcardBHGenerica : SpellcardBulletHell {
    
    public abstract float vel {  get; }
    public abstract float dam { get; }
    public abstract float giro { get; }

    protected static Bala PrefabBala
    {
        get
        {
            if (balaPrefab == null)
            {
                string ruta = "Bullet"; // <-- Pon aquí tu ruta real sin .prefab
                GameObject go = Resources.Load<GameObject>(ruta);

                if (go == null)
                {
                    Debug.LogError($"[Resources] No existe ningún archivo en Resources/{ruta}. Revisa el nombre de la carpeta o la ruta.");
                    return null;
                }

                balaPrefab = go.GetComponent<Bala>();
                if (balaPrefab == null)
                {
                    Debug.LogError($"[Resources] El prefab '{ruta}' existe, pero NO tiene el script Bala.cs en su objeto raíz.");
                }
            }
            return balaPrefab;
        }
    }
    private static Bala balaPrefab;
}
