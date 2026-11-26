using System;

abstract class Figure : IFigure
{
    protected string _color;
    protected bool _isVisible;

    public Figure(string color, bool isVisible)
    {
        _color = color;
        _isVisible = isVisible;
    }

    public virtual void MoveHorizontal(int x)
    {
    }

    public virtual void MoveVertical(int y)
    {
    }

    public virtual void ChangeColor(string color)
    {
        _color = color;
    }

    public bool IsVisible()
    {
        return _isVisible;
    }

    public void Show()
    {
        _isVisible = true;
    }

    public void Hide()
    {
        _isVisible = false;
    }

    public abstract void PrintOnConsole();
}