using UnityEngine;

// Displays a visual circle around a tower to show its attack range
public class TowerRangeIndicator : MonoBehaviour
{
    public GameObject rangeIndicatorPrefab;

    private GameObject rangeIndicator;
    private TowerAttack towerAttack;

    void Awake()
    {
        towerAttack = GetComponent<TowerAttack>();

        rangeIndicator = Instantiate(rangeIndicatorPrefab, transform);
        rangeIndicator.transform.localPosition = new Vector3(0f, 0.05f, 0f);

        UpdateRange();
        rangeIndicator.SetActive(false);
    }

    // Shows the towers attack range and updates its size
    public void ShowRange()
    {
        UpdateRange();
        rangeIndicator.SetActive(true);
    }

    // Hides the attack range indicator
    public void HideRange()
    {
        rangeIndicator.SetActive(false);
    }

    void Update()
    {
        if (rangeIndicator.activeSelf)
        {
            UpdateRange();
        }
    }

    // Keeps the indicators diameter matched to the towers current attack range
    void UpdateRange()
    {
        float diameter = towerAttack.attackRange * 2f;

        rangeIndicator.transform.localScale = new Vector3(
            diameter,
            0.005f,
            diameter
        );
    }
}
