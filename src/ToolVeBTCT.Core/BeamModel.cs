using System;
using System.Collections.Generic;

namespace ToolVeBTCT.Core
{
    public sealed class BeamSupportInput
    {
        public string AxisName { get; set; } = "1";
        public double ColumnWidthMm { get; set; } = 300.0;
    }

    public sealed class BeamSpanInput
    {
        public double SpanLengthMm { get; set; } = 4500.0;

        public int TopExtraLeftCount { get; set; } = 2;
        public int TopExtraLeftDiaMm { get; set; } = 18;

        public int TopExtraRightCount { get; set; } = 2;
        public int TopExtraRightDiaMm { get; set; } = 18;

        public int BottomExtraMidCount { get; set; } = 1;
        public int BottomExtraMidDiaMm { get; set; } = 18;

        public int StirrupDiaMm { get; set; } = 8;
        public int StirrupSpacingSupportMm { get; set; } = 150;
        public int StirrupSpacingMidMm { get; set; } = 200;
        public int StirrupLegs { get; set; } = 2;
    }

    public sealed class BeamModel
    {
        public string BeamName { get; set; } = "D1";
        public int Quantity { get; set; } = 1;
        public RebarGrade MainGrade { get; set; } = RebarGrade.CB400V;
        public RebarGrade StirrupGrade { get; set; } = RebarGrade.CB240T;

        public double WidthMm { get; set; } = 220.0;
        public double HeightMm { get; set; } = 500.0;
        public double CoverMm { get; set; } = 25.0;
        public double SlabThicknessMm { get; set; } = 120.0;
        public int ScaleDenominator { get; set; } = 25;

        public int TopMainCount { get; set; } = 2;
        public int TopMainDiaMm { get; set; } = 20;

        public int BottomMainCount { get; set; } = 3;
        public int BottomMainDiaMm { get; set; } = 20;

        /// <summary>
        /// Number of side (skin/web) bars per face (for beams with h >= 700mm).
        /// </summary>
        public int SideBarCountPerFace { get; set; } = 0;
        public int SideBarDiaMm { get; set; } = 12;

        public bool UseCadDiameterCode { get; set; } = false;

        public List<BeamSupportInput> Supports { get; set; } = new List<BeamSupportInput>();
        public List<BeamSpanInput> Spans { get; set; } = new List<BeamSpanInput>();

        public static BeamModel CreateDefault2Span()
        {
            return new BeamModel
            {
                BeamName = "D1",
                WidthMm = 220,
                HeightMm = 500,
                CoverMm = 25,
                SlabThicknessMm = 120,
                ScaleDenominator = 25,
                TopMainCount = 2,
                TopMainDiaMm = 20,
                BottomMainCount = 3,
                BottomMainDiaMm = 20,
                Supports = new List<BeamSupportInput>
                {
                    new BeamSupportInput { AxisName = "1", ColumnWidthMm = 300 },
                    new BeamSupportInput { AxisName = "2", ColumnWidthMm = 300 },
                    new BeamSupportInput { AxisName = "3", ColumnWidthMm = 300 }
                },
                Spans = new List<BeamSpanInput>
                {
                    new BeamSpanInput
                    {
                        SpanLengthMm = 4500,
                        TopExtraLeftCount = 2, TopExtraLeftDiaMm = 18,
                        TopExtraRightCount = 2, TopExtraRightDiaMm = 18,
                        BottomExtraMidCount = 1, BottomExtraMidDiaMm = 18,
                        StirrupDiaMm = 8, StirrupSpacingSupportMm = 150, StirrupSpacingMidMm = 200, StirrupLegs = 2
                    },
                    new BeamSpanInput
                    {
                        SpanLengthMm = 4200,
                        TopExtraLeftCount = 2, TopExtraLeftDiaMm = 18,
                        TopExtraRightCount = 2, TopExtraRightDiaMm = 18,
                        BottomExtraMidCount = 1, BottomExtraMidDiaMm = 18,
                        StirrupDiaMm = 8, StirrupSpacingSupportMm = 150, StirrupSpacingMidMm = 200, StirrupLegs = 2
                    }
                }
            };
        }

        public bool Validate(out string error)
        {
            if (string.IsNullOrWhiteSpace(BeamName))
            {
                error = "Tên dầm không được để trống.";
                return false;
            }
            if (WidthMm < 150 || WidthMm > 2000)
            {
                error = "Bề rộng dầm b phải nằm trong khoảng 150..2000 mm.";
                return false;
            }
            if (HeightMm < 200 || HeightMm > 3000)
            {
                error = "Chiều cao dầm h phải nằm trong khoảng 200..3000 mm.";
                return false;
            }
            if (CoverMm < 15 || CoverMm > 80)
            {
                error = "Lớp bảo vệ c phải nằm trong khoảng 15..80 mm.";
                return false;
            }
            if (TopMainCount < 2 || BottomMainCount < 2)
            {
                error = "Thép chủ trên và dưới phải có tối thiểu 2 thanh.";
                return false;
            }
            if (Spans.Count == 0)
            {
                error = "Dầm phải có ít nhất 1 nhịp.";
                return false;
            }
            if (Supports.Count != Spans.Count + 1)
            {
                error = "Số gối tựa phải bằng số nhịp + 1.";
                return false;
            }
            for (int i = 0; i < Supports.Count; i++)
            {
                if (Supports[i].ColumnWidthMm < 150 || Supports[i].ColumnWidthMm > 2000)
                {
                    error = $"Bề rộng cột gối thứ {i + 1} không hợp lệ (150..2000 mm).";
                    return false;
                }
            }
            for (int i = 0; i < Spans.Count; i++)
            {
                var sp = Spans[i];
                double minClear = Supports[i].ColumnWidthMm / 2.0 + Supports[i + 1].ColumnWidthMm / 2.0 + 300.0;
                if (sp.SpanLengthMm < minClear)
                {
                    error = $"Chiều dài nhịp {i + 1} quá nhỏ so với bề rộng cột gối.";
                    return false;
                }
                if (sp.StirrupSpacingSupportMm < 50 || sp.StirrupSpacingMidMm < 50)
                {
                    error = $"Bước cốt đai nhịp {i + 1} phải >= 50 mm.";
                    return false;
                }
            }
            error = string.Empty;
            return true;
        }
    }
}
