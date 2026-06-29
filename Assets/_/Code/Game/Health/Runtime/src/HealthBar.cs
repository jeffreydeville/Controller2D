using UnityEngine;
using UnityEngine.UI;
using HealthRuntime = Health.Runtime;
using PrimeTween;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private RectTransform _container;

    private void Start()
    {
        var health = FindObjectOfType<HealthRuntime.Health>();
        health.OnHPChangeNormalized += UpdateBar;
        health.OnDamage += HandelerTakeDmg;
        health.OnHeal +=HandelerTakeHeal;
    }

    private void HandelerTakeHeal()
    {
        Tween.Color(_fill, Color.darkGreen, duration: 0.2f, cycles: 4, cycleMode: CycleMode.Yoyo);
        
    }

    private void HandelerTakeDmg()
    {
        Tween.ShakeLocalPosition(transform, new Vector3(8f, 7f, 0f), duration: 1f, frequency: 40);
        Tween.Color(_fill, Color.darkRed, duration: 0.1f, cycles: 6, cycleMode: CycleMode.Yoyo);
    }

    
    
    private void UpdateBar(float normalized)
    {
        Tween.Custom(this, _fill.fillAmount, normalized, 1f, (target, val) =>
        {
            target._fill.fillAmount = val;
        });
        if (normalized <= 0)
        {
            
            Tween.UIAnchoredPosition(_container, new Vector2(_container.anchoredPosition.x, -3000f), duration: 1.5f, ease: Ease.InQuad);
            Tween.LocalRotation(_container, new Vector3(0f, 0f, -45f), duration: 0.5f,cycles:4,cycleMode:CycleMode.Incremental, ease: Ease.InQuad);
        }
    }
}