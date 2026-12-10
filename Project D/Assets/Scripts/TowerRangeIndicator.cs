using UnityEngine;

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

    public void ShowRange()
    {
        UpdateRange();
        rangeIndicator.SetActive(true);
    }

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
