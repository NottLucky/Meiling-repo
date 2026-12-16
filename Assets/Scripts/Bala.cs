using UnityEngine;

public class Bala : MonoBehaviour
{
    private float velocidad;
    private float giro = 0;
    public float damage;
    private float margen = 2f;
    public Entity owner;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public static Bala Crear(Bala prefab, Vector3 posicion, Quaternion rotacion, float vel, float dam, float giro, Color color, Entity owner)
    {
        Bala nuevaBala = Instantiate(prefab, posicion, rotacion);

        nuevaBala.velocidad = vel;
        nuevaBala.giro = giro;
        nuevaBala.damage = dam;
        nuevaBala.GetComponent<Renderer>().material.color = color;
        nuevaBala.owner = owner;

        return nuevaBala;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, giro * Time.deltaTime);
        transform.position += transform.forward * velocidad * Time.deltaTime;

        if (transform.position.x < -Character.limitX - margen || transform.position.x > Character.limitX + margen ||
            transform.position.y < -Character.limitY - margen || transform.position.y > Character.limitY + margen)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject != gameObject)
        {
            if (!other.TryGetComponent(out Entity entidad))
            {
                entidad = other.GetComponentInParent<Entity>();
                if (entidad != null) goto end;
                entidad = other.GetComponentInChildren<Entity>();
                if (entidad == null) return;
            }
            end:
            entidad.OnReceivedShot(this);
        }
    }
}
