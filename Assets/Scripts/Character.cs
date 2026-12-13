using Assets.Scripts;
using UnityEngine;

public class Character : Entity
{
    [Header("Movement")]
    public float speed = 7f;
    public float floating = 6f;
    public bool focused = false;
    public float focusSpeed = 5f;
    public float focusFloat = 3f;

    [Header("Spells")]
    public Spellcard[] spellbook;
    public float[] spellbookcooldown;
    public int bookSize = 4;
    public int selectedCard = 0;

    [Header("Map Limits")]
    public static float limitX = 17;
    public static float limitY = 9;

    [Header("Controllers")]
    public KeyCode[] spellTriggers;
    public KeyCode focus = KeyCode.LeftShift;
    
    public Color color = Color.HSVToRGB(187, 100, 100); //Azul Turquesa claro (en teoría)

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spellbook = new Spellcard[bookSize];
        spellbookcooldown = new float[bookSize];
        spellTriggers = new KeyCode[bookSize+1];
        spellTriggers[0] = KeyCode.Mouse0;
        spellTriggers[1] = KeyCode.Alpha1;
        spellTriggers[2] = KeyCode.Alpha2;
        spellTriggers[3] = KeyCode.Alpha3;
        spellTriggers[4] = KeyCode.Alpha4;

        spellbook[0] = StandardShoot.CreateInstance<StandardShoot>();
    }

    // Update is called once per frame
    void Update()
    {
        float verticalInput = Input.GetAxisRaw("Vertical");
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        focused = Input.GetKey(focus);
        if (focused)
        {
            verticalInput *= focusFloat;
            horizontalInput *= focusSpeed;
        } else
        {
            verticalInput *= floating;
            horizontalInput *= speed;
        }
        transform.Translate(Vector3.up * verticalInput * Time.deltaTime);
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime);

        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, -limitX, limitX);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, -limitY, limitY);
        transform.position = clampedPosition;

        if (Input.GetKeyDown(spellTriggers[1]))
        {
            selectedCard = 0;
        }
        else if (Input.GetKeyDown(spellTriggers[2]))
        {
            selectedCard = 1;
        }
        else if (Input.GetKeyDown(spellTriggers[3]))
        {
            selectedCard = 2;
        }
        else if (Input.GetKeyDown(spellTriggers[4]))
        {
            selectedCard = 3;
        }

        if (Input.GetKey(spellTriggers[0]))
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        Spellcard spellcard = spellbook[selectedCard];
        if (spellcard == null) {
            Debug.Log("No tienes una carta en esa posición");
            return;
        }
        if (Time.time < spellbookcooldown[selectedCard]) { return; }
        FireContext fireContext = new FireContext(this, transform.position, transform.rotation, color);
        spellcard.Lanzar(fireContext);
        spellbookcooldown[selectedCard] = Time.time + spellcard.cooldown;
    }
}
