using System;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ResourceMonitor.Controls
{
    /// <summary>
    /// A resource summary card with a usage ring and a small key/value list.
    /// </summary>
    public sealed partial class ResourceCard : UserControl
    {
        public ResourceCard()
        {
            InitializeComponent();
        }

        public void SetTitle(string title) => TitleText.Text = title;

        public void SetUsedPercent(double percent)
        {
            var value = Sanitize(percent);
            PercentText.Text = value.ToString("0.0");
            Ring.Value = value;
        }

        public void SetStats(params (string Label, string Value)[] items)
        {
            StatsPanel.Children.Clear();
            foreach (var (label, value) in items)
            {
                var row = new Grid { ColumnSpacing = 12 };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                var labelBlock = new TextBlock
                {
                    Text = label,
                    FontSize = 12,
                    Opacity = 0.7
                };

                var valueBlock = new TextBlock
                {
                    Text = string.IsNullOrWhiteSpace(value) ? "-" : value,
                    FontSize = 12,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    MaxLines = 1
                };
                Grid.SetColumn(valueBlock, 1);

                row.Children.Add(labelBlock);
                row.Children.Add(valueBlock);
                StatsPanel.Children.Add(row);
            }
        }

        private static double Sanitize(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
            {
                return 0;
            }

            return Math.Min(value, 100);
        }
    }
}
