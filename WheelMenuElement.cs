using UnityEngine;
using UnityEngine.UIElements;

public sealed class WheelMenuElement : VisualElement
{
    private WheelElement _background;
    private VisualElement _icon;
    private Label _label;

    private Color _normalColor = new(0.2f, 0.2f, 0.2f, 1f);
    private Color _hoverColor = new(0.4f, 0.6f, 1f, 1f);
    //private Color _selectedColor = new(1f, 0.8f, 0.2f, 1f);

    public int Index { get; private set; }
    public float CenterAngle { get; private set; }

    public WheelMenuElement(int index, float centerAngle, float partAngle, float outerRadius, float innerRadius, float wheelDistance)
    {
        Index = index;
        CenterAngle = centerAngle;

        style.position = Position.Absolute;
        style.left = 0;
        style.top = 0;

        // 背景（扇形）
        _background = new WheelElement
        {
            OuterRadius = outerRadius,
            InnerRadius = innerRadius,
            StartDeg = centerAngle - partAngle * 0.5f,
            EndDeg = centerAngle + partAngle * 0.5f,
            FillColor = _normalColor
        };

        float pushDistance = wheelDistance;   //扇形同士に隙間
        Vector2 offset = DegToDir(centerAngle) * pushDistance;
        _background.style.position = Position.Absolute;
        _background.style.left = offset.x;
        _background.style.top = offset.y;
        _background.style.width = (outerRadius + wheelDistance) * 2;
        _background.style.height = (outerRadius + wheelDistance) * 2;

        Add(_background);

        // アイコン
        _icon = new VisualElement();
        _icon.style.position = Position.Absolute;
        _icon.style.width = 40;
        _icon.style.height = 40;

        Add(_icon);

        // テキスト
        _label = new Label();
        _label.style.position = Position.Absolute;
        _label.style.unityTextAlign = TextAnchor.MiddleCenter;
        _label.style.color = Color.white;

        Add(_label);

        // 初期配置
        UpdateContentPosition(outerRadius, innerRadius);
    }
/*
    // アイコン設定
    public void SetIcon(Texture2D texture)
    {
        _icon.style.backgroundImage = new StyleBackground(texture);
    }
*/
    // テキスト設定
    public void SetText(string text)
    {
        _label.text = text;
    }

    // 状態変更
    public void SetNormal()
    {
        _background.FillColor = _normalColor;
        _background.MarkDirtyRepaint();
    }

    public void SetHover()
    {
        _background.FillColor = _hoverColor;
        _background.MarkDirtyRepaint();
    }
/*
    public void SetSelected()
    {
        _background.FillColor = _selectedColor;
        _background.MarkDirtyRepaint();
    }
*/
    // アイコンとテキストの位置を円周方向に配置
    private void UpdateContentPosition(float outerRadius, float innerRadius)
    {
        float radius = (outerRadius + innerRadius) * 0.5f;

        Vector2 center = new Vector2(outerRadius, outerRadius);
        Vector2 pos = center + DegToDir(CenterAngle) * radius;

        // アイコン中央配置
        _icon.style.left = pos.x - 20;
        _icon.style.top = pos.y - 20;

        // テキストは少し下に
        _label.style.left = pos.x - 30;
        _label.style.top = pos.y + 10;
        _label.style.width = 80;
    }

    private static Vector2 DegToDir(float deg)
    {
        float rad = deg * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }
}

