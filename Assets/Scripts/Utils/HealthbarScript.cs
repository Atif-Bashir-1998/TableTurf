using UnityEngine;
using UnityEngine.UI;

public class HealthbarScript : MonoBehaviour
{
    [SerializeField] private Image healthbarSprite;
    [SerializeField] private float reducedSpeed = 1;
    private float target = 1;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    public void UpdateHealthBar(float maxHealth, float currentHealth)
    {
        target = currentHealth / maxHealth;
    }

    void Update()
    {
        transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);

        healthbarSprite.fillAmount = Mathf.MoveTowards(healthbarSprite.fillAmount, target, reducedSpeed * Time.deltaTime);
    }

}
