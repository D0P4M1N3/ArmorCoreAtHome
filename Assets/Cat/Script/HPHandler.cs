using UnityEngine;
using TMPro;
using static UnityEngine.Rendering.DebugUI.Table;

public class HPHandler : MonoBehaviour
{
    public int maxHP = 100;
    private int currentHP;

    public GameObject damagePopupPrefab;

    void Start()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);
        ShowDamagePopup(damage);

        if (currentHP <= 0)
        {
            Debug.Log($"{gameObject.name} has died.");
        }
    }

    private void ShowDamagePopup(int damageAmount)
    {
        if (damagePopupPrefab != null)
        {
            var pop = Instantiate(damagePopupPrefab, transform.position + new Vector3(0, 1f, 0), Quaternion.identity);
            pop.GetComponent<TMP_Text>().text = damageAmount.ToString();

        }
        else
        {
            Debug.LogWarning($"{gameObject.name}: damagePopupPrefab is not assigned!");
        }
    }

}


