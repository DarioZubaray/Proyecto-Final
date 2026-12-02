using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

using BE.Properties;
using BLL.Helpers;

using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.Statistics;
using ScottPlot.WinForms;

namespace TrabajoFinal_DarioZubaray
{
    internal static class ReportChartHelper
    {
        #region Clases Auxiliares
        internal sealed class StudentAverage
        {
            public string StudentName { get; set; }
            public decimal? Average { get; set; }
        }
        #endregion

        #region Constantes
        private static readonly Color PassColor = new Color(46, 125, 50);
        private static readonly Color FailColor = new Color(198, 40, 40);
        private static readonly Color EmptyColor = new Color(158, 158, 158);
        private static readonly Color AverageLineColor = new Color(21, 101, 192);
        private const int MaxStudentNameLength = 20;
        #endregion

        #region Métodos Públicos
        internal static bool HasGradeData(IList<StudentAverage> students)
        {
            return students != null && students.Any(s => s.Average.HasValue);
        }

        internal static void Clear(TableLayoutPanel host)
        {
            if (host == null)
            {
                return;
            }

            foreach (FormsPlot plot in host.Controls.OfType<FormsPlot>().ToList())
            {
                host.Controls.Remove(plot);
                plot.Dispose();
            }
        }

        internal static void Refresh(TableLayoutPanel host)
        {
            if (host == null)
            {
                return;
            }

            foreach (FormsPlot plot in host.Controls.OfType<FormsPlot>())
            {
                plot.Refresh();
            }
        }

        internal static void Render(
            TableLayoutPanel host,
            string themeCode,
            IList<StudentAverage> students,
            int approved,
            int failed,
            int noGrades)
        {
            Clear(host);

            if (host == null || !HasGradeData(students))
            {
                return;
            }

            decimal[] averages = students
                .Where(s => s.Average.HasValue)
                .Select(s => s.Average.Value)
                .ToArray();

            decimal generalAverage = averages.Average();

            FormsPlot donut = CreatePlot(themeCode);
            RenderDonut(donut.Plot, approved, failed, noGrades, themeCode);
            host.Controls.Add(donut, 0, 0);

            FormsPlot histogram = CreatePlot(themeCode);
            RenderHistogram(histogram.Plot, averages, themeCode);
            host.Controls.Add(histogram, 1, 0);

            FormsPlot bars = CreatePlot(themeCode);
            RenderAverageBars(bars.Plot, students, generalAverage, themeCode);
            host.Controls.Add(bars);
            host.SetColumn(bars, 0);
            host.SetRow(bars, 1);
            host.SetColumnSpan(bars, 2);
            host.SetRowSpan(bars, 1);

            foreach (FormsPlot plot in host.Controls.OfType<FormsPlot>())
            {
                plot.Refresh();
            }
        }
        #endregion

        #region Métodos Privados
        private static FormsPlot CreatePlot(string themeCode)
        {
            bool dark = IsDark(themeCode);

            return new FormsPlot
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                BackColor = dark
                    ? System.Drawing.Color.FromArgb(30, 30, 30)
                    : System.Drawing.Color.White
            };
        }

        private static bool IsDark(string themeCode)
        {
            return ThemeHelper.ResolveTheme(themeCode) == ThemeHelper.Dark;
        }

        private static void ApplyStyle(Plot plot, string themeCode)
        {
            bool dark = IsDark(themeCode);

            plot.SetStyle(dark
                ? new ScottPlot.PlotStyles.Dark()
                : new ScottPlot.PlotStyles.Light());

            plot.Legend.BackgroundColor = dark ? new Color(45, 45, 48) : new Color(255, 255, 255);
            plot.Legend.FontColor = dark ? new Color(220, 220, 220) : new Color(30, 30, 30);
            plot.Legend.OutlineColor = dark ? new Color(90, 90, 90) : new Color(180, 180, 180);
        }

        private static void RenderDonut(
            Plot plot,
            int approved,
            int failed,
            int noGrades,
            string themeCode)
        {
            ApplyStyle(plot, themeCode);
            plot.Title(Resources.Chart_TitlePassFail);

            int total = approved + failed + noGrades;

            if (total <= 0)
            {
                return;
            }

            List<PieSlice> slices = new List<PieSlice>();
            AddSlice(slices, approved, PassColor, Resources.Chart_LegendApproved, total);
            AddSlice(slices, failed, FailColor, Resources.Chart_LegendFailed, total);
            AddSlice(slices, noGrades, EmptyColor, Resources.Chart_LegendNoGrades, total);

            if (slices.Count == 0)
            {
                return;
            }

            Color sliceLabelColor = IsDark(themeCode)
                ? new Color(235, 235, 235)
                : new Color(30, 30, 30);

            foreach (PieSlice slice in slices)
            {
                slice.LabelStyle.ForeColor = sliceLabelColor;
            }

            Pie pie = plot.Add.Pie(slices);
            pie.DonutFraction = 0.55;
            plot.Axes.Bottom.IsVisible = false;
            plot.Axes.Left.IsVisible = false;
            plot.Grid.IsVisible = false;
            plot.DataBorder.IsVisible = false;
            plot.ShowLegend(Alignment.UpperRight);
        }

        private static void AddSlice(
            List<PieSlice> slices,
            int value,
            Color color,
            string label,
            int total)
        {
            if (value <= 0)
            {
                return;
            }

            string percent = ((double)value * 100d / total).ToString("0.#") + "%";

            slices.Add(new PieSlice(value, color, percent)
            {
                LegendText = string.Format("{0} ({1})", label, value)
            });
        }

        private static void RenderHistogram(Plot plot, decimal[] averages, string themeCode)
        {
            ApplyStyle(plot, themeCode);
            plot.Title(Resources.Chart_TitleHistogram);

            if (averages.Length == 0)
            {
                return;
            }

            Histogram histogram = Histogram.WithBinSize(1, lastBin: 10.5, firstBin: -0.5);

            foreach (decimal average in averages)
            {
                histogram.Add((double)average);
            }

            var histogramPlot = plot.Add.Histogram(histogram);

            foreach (Bar bar in histogramPlot.Bars)
            {
                bar.FillStyle.Color = PassColor.Lighten(0.45);
            }

            plot.Add.VerticalLine(
                (double)ReportStatisticsHelper.MinimumPassingGrade,
                2,
                FailColor,
                LinePattern.Dashed);

            plot.XLabel(Resources.Chart_AxisGrade);
            plot.YLabel(Resources.Chart_AxisFrequency);
            plot.Axes.SetLimitsX(0, 10);
        }

        private static void RenderAverageBars(
            Plot plot,
            IList<StudentAverage> students,
            decimal generalAverage,
            string themeCode)
        {
            ApplyStyle(plot, themeCode);
            plot.Title(Resources.Chart_TitleAverageByStudent);

            List<StudentAverage> ordered = students
                .Where(s => s.Average.HasValue)
                .OrderBy(s => s.Average.Value)
                .ToList();

            if (ordered.Count == 0)
            {
                return;
            }

            List<Bar> bars = new List<Bar>();

            for (int i = 0; i < ordered.Count; i++)
            {
                StudentAverage student = ordered[i];

                bars.Add(new Bar
                {
                    Position = i,
                    Value = (double)student.Average.Value,
                    FillStyle = new FillStyle
                    {
                        Color = student.Average.Value >= ReportStatisticsHelper.MinimumPassingGrade
                            ? PassColor
                            : FailColor
                    },
                    Size = 0.7
                });
            }

            BarPlot barPlot = plot.Add.Bars(bars);
            barPlot.Horizontal = true;

            double[] positions = bars.Select(b => b.Position).ToArray();
            string[] labels = ordered.Select(s => ShortName(s.StudentName)).ToArray();

            plot.Axes.Left.SetTicks(positions, labels);
            plot.Axes.Left.TickLabelStyle.FontSize = 10;

            var averageLine = plot.Add.VerticalLine(
                (double)generalAverage,
                2,
                AverageLineColor,
                LinePattern.Dashed);

            averageLine.LegendText = Resources.Chart_LineGeneralAverage;

            plot.XLabel(Resources.Chart_AxisAverage);
            plot.YLabel(Resources.Chart_AxisStudent);
            plot.Axes.SetLimitsX(0, 10);
            plot.ShowLegend(Alignment.LowerRight);
        }

        private static string ShortName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "-";
            }

            string trimmed = name.Trim();

            return trimmed.Length <= MaxStudentNameLength
                ? trimmed
                : trimmed.Substring(0, MaxStudentNameLength - 3) + "...";
        }
        #endregion
    }
}
