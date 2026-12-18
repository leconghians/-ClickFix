using System;

sealed class ClickFilter
{
    public int Delay = 100;
    public bool Enabled = true;
    public int Blocked { get; private set; }
    bool suppressRelease, armed;
    uint released;
    int x, y;

    public bool Block(bool down, uint time, int px, int py)
    {
        if (down)
        {
            suppressRelease = Enabled && armed && unchecked(time - released) < Delay
                && Math.Abs((long)px - x) <= 4 && Math.Abs((long)py - y) <= 4;
            if (suppressRelease) Blocked++;
            else armed = false;
            return suppressRelease;
        }
        // Always pair a suppressed press with its release, even after pausing.
        if (suppressRelease)
        {
            suppressRelease = false;
            return true;
        }
        released = time;
        x = px;
        y = py;
        armed = Enabled;
        return false;
    }
}
