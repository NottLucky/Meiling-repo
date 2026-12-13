using UnityEngine;

public class Bala : MonoBehaviour
{
    private float velocidad;
    private float giro = 0;
    private float damage;
    private float margen = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public static Bala Crear(Bala prefab, Vector3 posicion, Quaternion rotacion, float vel, float dam, float giro, Color color)
    {
        Bala nuevaBala = Instantiate(prefab, posicion, rotacion);

        nuevaBala.velocidad = vel;
        nuevaBala.giro = giro;
        nuevaBala.damage = dam;
        nuevaBala.GetComponent<Renderer>().material.color = color;

        return nuevaBala;
    }


    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, giro * Time.deltaTime);
        transform.position += transform.right * velocidad * Time.deltaTime;

        if (transform.position.x < -Character.limitX - margen || transform.position.x > Character.limitX + margen ||
            transform.position.y < -Character.limitY - margen || transform.position.y > Character.limitY + margen)
        {
            Destroy(gameObject);
        }
    }
}
