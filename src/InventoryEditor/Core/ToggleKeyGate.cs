namespace InventoryEditor
{
    // Update and IMGUI can report the same physical key press.
    internal sealed class ToggleKeyGate
    {
        int lastFrame = -1;
        bool held;

        internal bool Press(int frame, bool freshDown, bool requiredKeysHeld)
        {
            if (lastFrame == frame || (held && !freshDown)) return false;
            held = true;
            lastFrame = frame;
            return requiredKeysHeld;
        }

        internal void Release() => held = false;
    }
}
