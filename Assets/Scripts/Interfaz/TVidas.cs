using TMPro;
using UnityEngine;

public class TVidas : MonoBehaviour
{
    private TextMeshProUGUI textMeshPro;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textMeshPro = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void refresh(float health)
    {
        textMeshPro.text = "Vidas: " + health;
    }
}
