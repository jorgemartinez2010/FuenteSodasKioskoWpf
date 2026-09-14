using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FuenteSodasKioskoWpf.Services;

public static class DragScrollBehavior
{
    private const double DragThreshold = 8; // píxeles antes de considerar que es drag

    public static readonly DependencyProperty IsDragScrollEnabledProperty =
        DependencyProperty.RegisterAttached(
            "IsDragScrollEnabled",
            typeof(bool),
            typeof(DragScrollBehavior),
            new PropertyMetadata(false, OnIsDragScrollEnabledChanged));

    public static bool GetIsDragScrollEnabled(DependencyObject obj) =>
        (bool)obj.GetValue(IsDragScrollEnabledProperty);

    public static void SetIsDragScrollEnabled(DependencyObject obj, bool value) =>
        obj.SetValue(IsDragScrollEnabledProperty, value);

    private class DragState
    {
        public bool IsDragging;
        public Point StartPoint;
        public double StartVerticalOffset;
    }

    private static readonly ConditionalWeakTable<ScrollViewer, DragState> States = new();

    private static void OnIsDragScrollEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not ScrollViewer scrollViewer) return;

        if ((bool)e.NewValue)
        {
            scrollViewer.PreviewMouseLeftButtonDown += OnPreviewMouseDown;
            scrollViewer.PreviewMouseMove += OnPreviewMouseMove;
            scrollViewer.PreviewMouseLeftButtonUp += OnPreviewMouseUp;
        }
        else
        {
            scrollViewer.PreviewMouseLeftButtonDown -= OnPreviewMouseDown;
            scrollViewer.PreviewMouseMove -= OnPreviewMouseMove;
            scrollViewer.PreviewMouseLeftButtonUp -= OnPreviewMouseUp;
        }
    }

    private static void OnPreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        var sv = (ScrollViewer)sender;
        var state = States.GetOrCreateValue(sv);

        state.StartPoint = e.GetPosition(sv);
        state.StartVerticalOffset = sv.VerticalOffset;
        state.IsDragging = false;
        // Sin capturar todavía: dejamos que el click/tap normal siga su curso
    }

    private static void OnPreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed) return;

        var sv = (ScrollViewer)sender;
        if (!States.TryGetValue(sv, out var state)) return;

        var current = e.GetPosition(sv);
        var delta = state.StartPoint.Y - current.Y;

        if (!state.IsDragging)
        {
            if (Math.Abs(delta) < DragThreshold) return;

            state.IsDragging = true;
            Mouse.Capture(sv); // a partir de aquí, "robamos" el gesto a los hijos
        }

        sv.ScrollToVerticalOffset(state.StartVerticalOffset + delta);
        e.Handled = true; // el CheckBox/Button ya no ve este movimiento
    }

    private static void OnPreviewMouseUp(object sender, MouseButtonEventArgs e)
    {
        var sv = (ScrollViewer)sender;
        if (!States.TryGetValue(sv, out var state)) return;

        if (state.IsDragging)
        {
            e.Handled = true; // evita que se dispare un "click" al soltar
            sv.ReleaseMouseCapture();
        }

        state.IsDragging = false;
    }
}