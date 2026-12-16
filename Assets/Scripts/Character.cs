using Assets.Scripts;
using UnityEngine;

public class Character : Entity
{
    [Header("Movement")]
    public bool focused = false;
    public float focusSpeed = 5f;
    public float focusFloat = 3f;

    [Header("Map Limits")]
    public static float limitX = 17;
    public static float limitY = 9;

    [Header("Controllers")]
    public KeyCode[] spellTriggers;
    public KeyCode focus;

    private TVidas vidas;

    protected override void InitStats()
    {
        health = 10;
        speed = 7;
        floatSpeed = 6;
        color = Color.HSVToRGB(187, 100, 100); //Azul Turquesa claro (en teoría)
        bookSize = 4;

        spellTriggers = new KeyCode[bookSize+1];
        spellTriggers[0] = KeyCode.Mouse0;
        spellTriggers[1] = KeyCode.Alpha1;
        spellTriggers[2] = KeyCode.Alpha2;
        spellTriggers[3] = KeyCode.Alpha3;
        spellTriggers[4] = KeyCode.Alpha4;
        focus = KeyCode.LeftShift;

        if (vidas = FindFirstObjectByType<TVidas>()) {
            vidas.refresh(health);
        }
    }
    protected override void AddSpells()
    {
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
            verticalInput *= floatSpeed;
            horizontalInput *= speed;
        }
        transform.Translate(Vector3.up * verticalInput * Time.deltaTime);
        transform.Translate(Vector3.forward * horizontalInput * Time.deltaTime);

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

    public override void OnReceivedShot(Bala bala)
    {
        if (bala == null || bala.owner == this) { return; }
        health -= bala.damage;
        Destroy(bala.gameObject);
        vidas.refresh(health);
        if (health <= 0) Die();
    }
}
