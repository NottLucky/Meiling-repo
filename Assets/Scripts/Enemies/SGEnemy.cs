using UnityEngine;

public class SGEnemy : Enemy
{
    public Vector3 arrivePosition;

    protected override void InitStats()
    {
        health = 1;
        speed = 12;
        bookSize = 1;
        color = Color.HSVToRGB(0, 55, 100);
    }
    protected override void AddSpells()
    {
        spellbook[0] = ScriptableObject.CreateInstance<AimedShoot>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, arrivePosition) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, arrivePosition, speed * Time.deltaTime);
        } else {
            objetivo = character.transform.position;
            Shoot();
        }
    }

    public static SGEnemy Crear(Vector3 arrivePosition, Vector3 startPosition, Quaternion rotation, GameObject prefab)
    {
        GameObject enemyPrefab = Instantiate(prefab, startPosition, rotation);
        SGEnemy enemy = enemyPrefab.GetComponent<SGEnemy>();

        enemy.arrivePosition = arrivePosition;

        return enemy;
    }
}
