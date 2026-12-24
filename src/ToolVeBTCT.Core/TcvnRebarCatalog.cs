using System;
using System.Collections.Generic;

namespace ToolVeBTCT.Core
{
    public enum RebarGrade
    {
        CB240T,
        CB300V,
        CB400V,
        CB500V
    }

    public static class TcvnRebarCatalog
    {
        public static readonly int[] StandardDiameters =
        {
            6, 8, 10, 12, 14, 16, 18, 20, 22, 25, 28, 32, 36, 40
        };

        private static readonly Dictionary<int, double> UnitWeightsKgPerM = new Dictionary<int, double>
        {
            { 6, 0.222 },
            { 8, 0.395 },
            { 10, 0.617 },
            { 12, 0.888 },
            { 14, 1.208 },
            { 16, 1.578 },
            { 18, 1.998 },
            { 20, 2.466 },
            { 22, 2.984 },
            { 25, 3.853 },
            { 28, 4.834 },
            { 32, 6.313 },
            { 36, 7.990 },
            { 40, 9.865 }
        };

        public static double GetUnitWeightKgPerM(int diameterMm)
        {
            if (UnitWeightsKgPerM.TryGetValue(diameterMm, out double w))
            {
                return w;
            }
            return Math.Round(Math.PI * diameterMm * diameterMm / 4.0 * 7850.0 / 1_000_000.0, 3);
        }

        public static double GetAreaMm2(int diameterMm)
        {
            return Math.PI * diameterMm * diameterMm / 4.0;
        }

        public static double GetTotalWeightKg(int diameterMm, double lengthMm, int quantity)
        {
            return GetUnitWeightKgPerM(diameterMm) * (lengthMm / 1000.0) * quantity;
        }

        public static string FormatBarLabel(int count, int diameterMm, bool useCadDiameterCode = false)
        {
            string sym = useCadDiameterCode ? "%%c" : "Ø";
            return $"{count}{sym}{diameterMm}";
        }

        public static string FormatStirrupLabel(int diameterMm, int spacingSupportMm, int spacingMidMm, bool useCadDiameterCode = false)
        {
            string sym = useCadDiameterCode ? "%%c" : "Ø";
            if (spacingSupportMm == spacingMidMm)
            {
                return $"{sym}{diameterMm}a{spacingSupportMm}";
            }
            return $"{sym}{diameterMm}a{spacingSupportMm}/{spacingMidMm}";
        }

        /// <summary>
        /// TCVN 5574:2018 simplified default anchorage length (mm) for B20-B25 concrete.
        /// Rounded up to nearest 50 mm.
        /// </summary>
        public static int GetDefaultAnchorageLengthMm(int diameterMm, RebarGrade grade = RebarGrade.CB400V, bool inTension = true)
        {
            double factor = grade switch
            {
                RebarGrade.CB240T => 30.0,
                RebarGrade.CB300V => 32.0,
                RebarGrade.CB400V => 38.0,
                RebarGrade.CB500V => 42.0,
                _ => 38.0
            };
            if (!inTension)
            {
                factor *= 0.75;
            }
            double raw = Math.Max(250.0, factor * diameterMm);
            return (int)(Math.Ceiling(raw / 50.0) * 50.0);
        }

        /// <summary>
        /// Default 90-degree hook extension length (mm) per TCVN detailing practice.
        /// </summary>
        public static int GetDefaultHookLengthMm(int diameterMm)
        {
            int raw = Math.Max(150, 10 * diameterMm);
            return (int)(Math.Ceiling(raw / 50.0) * 50.0);
        }

        /// <summary>
        /// Default stirrup hook extension length (135 deg hook = max(10d, 75mm)).
        /// </summary>
        public static int GetStirrupHookLengthMm(int diameterMm)
        {
            return Math.Max(75, 10 * diameterMm);
        }
    }
}
