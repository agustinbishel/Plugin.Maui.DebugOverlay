using System.Diagnostics;
using System.Reflection;
using Microsoft.Maui.Graphics;

namespace Plugin.Maui.DebugOverlay;

public class DeveloperOverlay : WindowOverlay
{
    private DeveloperRibbonElement _ribbonElement;
    private DeveloperOverlayPanel _overlayPanel;

    private Color _ribbonColor;
    private bool _isPanelVisible;
    private DateTime _lastTapTime = DateTime.MinValue;
    private const int TapDebounceMs = 300; // 300ms debounce

    public DeveloperOverlay(IWindow window, Color ribbonColor = null, bool diagnosticsEnabled = true, string ribbonLabel = "DEBUG") : base(window)
    {
        _ribbonColor = ribbonColor ?? Colors.MediumPurple;

        // Create ribbon element with customizable label
        _ribbonElement = new DeveloperRibbonElement(this, labelText: ribbonLabel, ribbonColor: _ribbonColor);
        this.AddWindowElement(_ribbonElement);

        // Create panel element (initially hidden)
        _overlayPanel = new DeveloperOverlayPanel(this, panelBackgroundColor: Color.FromArgb("#E0000000"), diagnosticsEnabled: diagnosticsEnabled);
        this.AddWindowElement(_overlayPanel);

        _isPanelVisible = false;

        Debug.WriteLine("DeveloperOverlay created with ribbon and panel elements");
        this.Tapped += DeveloperOverlay_Tapped;
    }

    private void DeveloperOverlay_Tapped(object? sender, WindowOverlayTappedEventArgs e)
    {
        var currentTime = DateTime.Now;
        var timeSinceLastTap = (currentTime - _lastTapTime).TotalMilliseconds;
        
        Debug.WriteLine($"Overlay tapped at point: {e.Point.X}, {e.Point.Y} (time since last tap: {timeSinceLastTap}ms)");
        
        // Debounce rapid taps to prevent double-tap issues
        if (timeSinceLastTap < TapDebounceMs)
        {
            Debug.WriteLine($"Tap ignored due to debouncing (< {TapDebounceMs}ms)");
            return;
        }
        
        _lastTapTime = currentTime;
        
        try
        {
            // If panel is visible, consume ALL taps to prevent pass-through
            if (_isPanelVisible)
            {
                Debug.WriteLine("Panel is visible - consuming tap to prevent pass-through");
                _overlayPanel.HandleTap(e.Point);
                return; // Always return early when panel is visible
            }

            // Panel is not visible - check if ribbon was tapped
            if (_ribbonElement.Contains(e.Point))
            {
                Debug.WriteLine($"=== RIBBON TAPPED: _isPanelVisible = {_isPanelVisible}, showing panel ===");
                TogglePanel();
                return;
            }
            
            // Panel not visible and ribbon not tapped - let tap pass through
            Debug.WriteLine("No overlay interaction - allowing tap to pass through");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error handling tap: {ex.Message}");
        }
    }

    public void ShowPanel()
    {
        if (!_isPanelVisible)
        {
            _isPanelVisible = true;
            _overlayPanel.Show();
            Debug.WriteLine("developer panel shown");
        }
    }

    public void HidePanel()
    {
        if (_isPanelVisible)
        {
            _isPanelVisible = false;
            _overlayPanel.Hide();
            Debug.WriteLine("=== DEVELOPER OVERLAY: Panel hidden, _isPanelVisible = false ===");
        }
    }

    public void TogglePanel()
    {
        if (_isPanelVisible)
            HidePanel();
        else
            ShowPanel();
    }

    public override void HandleUIChange()
    {
        base.HandleUIChange();
        
        // Invalidate to force redraw of all elements
        this.Invalidate();
    }
}
