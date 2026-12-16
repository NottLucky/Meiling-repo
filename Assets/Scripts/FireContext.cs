using UnityEngine;

namespace Assets.Scripts
{
    public readonly struct FireContext
    {
        public readonly Entity dueno;
        public readonly Vector3 posicionInicial;
        public readonly Vector3 posicionObjetivo;
        public readonly Quaternion rotation;
        public readonly Color color;

        public FireContext(Entity dueno, Vector3 origin, Quaternion rotation, Color color, Vector3 objetivo)
        {
            this.dueno = dueno;
            this.posicionInicial = origin;
            this.rotation = rotation;
            this.color = color;
            this.posicionObjetivo = objetivo;
        }
    }
}
