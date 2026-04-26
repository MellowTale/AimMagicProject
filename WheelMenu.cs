using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class WheelMenu : VisualElement
{
    public readonly List<WheelMenuElement> _elements = new();
    public int _selectedIndex = 0;
    private readonly int _partCount;
    private readonly float _stepAngle;
    //private readonly float _partAngle;
    private readonly float _outerRadius;
    private readonly float _innerRadius;
    private readonly float _wheelDistance;

    public WheelMenu(int partCount, float outerRadius, float innerRadius, float wheelDistance)
    {
        _partCount = partCount;
        _stepAngle = 360f / partCount;
        _outerRadius = outerRadius;
        _innerRadius = innerRadius;
        _wheelDistance = wheelDistance;
        float wheelRadius = outerRadius + wheelDistance;
        style.position = Position.Absolute;
        style.left = Screen.width / 2 - wheelRadius;
        style.top = Screen.height / 2 - wheelRadius;  //円を広げた分足してる
        style.width = wheelRadius * 2;
        style.height = wheelRadius * 2;

        Build();
    }

    private void Build() 
    {
        Clear();
        _elements.Clear();
        for (int i = 0; i < _partCount; i++)
        {
            float angle = -90f + i * _stepAngle;
            var part = new WheelMenuElement(i, angle, _stepAngle, _outerRadius, _innerRadius, _wheelDistance);
            Add(part);
            _elements.Add(part);
        }
    }

    public void ResetMenuColor()
    {
        SetSelectedIndex(-1);
    }

    public void UpdateSelection(Vector2 mousePos)
    {
        Vector2 center = contentRect.center;
        center = new Vector2(center.x + resolvedStyle.left, center.y + resolvedStyle.top);

        Vector2 dir = mousePos - center;
        float distance = dir.magnitude;

        // 内側すぎるなら未選択
        if (distance < _innerRadius)
        {
            SetSelectedIndex(-1);
            return;
        }

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        int nearestIndex = GetNearestElementIndex(angle);
        SetSelectedIndex(nearestIndex);
    }

    private int GetNearestElementIndex(float angle)
    {
        int bestIndex = -1;
        float smallestDiff = float.MaxValue;

        foreach (var ele in _elements)
        {
            float diff = Mathf.Abs(Mathf.DeltaAngle(angle, ele.CenterAngle));
            if (diff < smallestDiff)
            {
                smallestDiff = diff;
                bestIndex = ele.Index;
            }
        }

        // 区画の半分角度以上ズレてたら選ばない
        if (smallestDiff > _stepAngle * 0.5f)
            return -1;

        return bestIndex;
    }

    private void SetSelectedIndex(int index)
    {
        if(_selectedIndex == index) return;
        _selectedIndex = index;
        foreach (var seg in _elements)
        {
            if (seg.Index == _selectedIndex)
                seg.SetHover();
            else
                seg.SetNormal();
        }
    }
}
