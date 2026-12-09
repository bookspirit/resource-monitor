using System;
using System.Collections.ObjectModel;

using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using Microsoft.UI.Xaml.Controls;

namespace ResourceMonitor.Controls
{
    /// <summary>
    /// A live line chart with a rolling history window.
    /// </summary>
    public sealed partial class ChartPanel : UserControl
    {
        private const int MaxPoints = 60;

        private readonly ObservableCollection<ObservableValue> _values = new();

        public ChartPanel()
        {
            InitializeComponent();

            for (var i = 0; i < MaxPoints; i++)
            {
                _values.Add(new ObservableValue(0));
            }

            Chart.Series = new ISeries[]
            {
                new LineSeries<ObservableValue>
                {
                    Values = _values,
                    Fill = null,
                    GeometrySize = 0,
                    LineSmoothness = 0
                }
            };
        }

        public void Configure(string title, string unit)
        {
            TitleText.Text = title;
            UnitText.Text = unit;
        }

        public void AddValue(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
            {
                value = 0;
            }

            _values.Add(new ObservableValue(value));
            while (_values.Count > MaxPoints)
            {
                _values.RemoveAt(0);
            }

            ValueText.Text = value.ToString("N1");
        }
    }
}
