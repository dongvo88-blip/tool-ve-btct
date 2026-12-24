using System;
using System.Collections.Generic;
using System.Linq;

namespace ToolVeBTCT.Core
{
    public sealed class BeamDrawingPlan
    {
        public List<LineSeg2> Lines { get; } = new List<LineSeg2>();
        public List<Polyline2> Polylines { get; } = new List<Polyline2>();
        public List<Circle2> Circles { get; } = new List<Circle2>();
        public List<TextSpec> Texts { get; } = new List<TextSpec>();
        public List<DimSpec> Dims { get; } = new List<DimSpec>();
        public List<RebarItemSpec> RebarItems { get; } = new List<RebarItemSpec>();
    }

    public static class BeamGeometryEngine
    {
        public static BeamDrawingPlan Build(BeamModel model, Pt2 origin)
        {
            if (!model.Validate(out string err))
            {
                throw new ArgumentException(err);
            }

            var plan = new BeamDrawingPlan();
            double scale = Math.Max(1.0, model.ScaleDenominator);
            double textH = 2.5 * scale;   // ~2.5mm on paper
            double titleH = 3.5 * scale;  // ~3.5mm on paper

            // Elevation coordinates: origin.X = Axis 1 center, origin.Y = Beam soffit (bottom)
            double h = model.HeightMm;
            double b = model.WidthMm;
            double c = model.CoverMm;
            double stubH = Math.Max(350.0, h * 0.8);

            // 1. Compute support X centers
            double[] axisX = new double[model.Supports.Count];
            axisX[0] = origin.X;
            for (int i = 0; i < model.Spans.Count; i++)
            {
                axisX[i + 1] = axisX[i] + model.Spans[i].SpanLengthMm;
            }

            double firstLeftFace = axisX[0] - model.Supports[0].ColumnWidthMm / 2.0;
            double lastRightFace = axisX[axisX.Length - 1] + model.Supports[model.Supports.Count - 1].ColumnWidthMm / 2.0;
            double beamTopY = origin.Y + h;
            double beamBotY = origin.Y;

            // 2. Draw Axes + Bubbles
            for (int i = 0; i < model.Supports.Count; i++)
            {
                double x = axisX[i];
                double colW = model.Supports[i].ColumnWidthMm;
                double leftF = x - colW / 2.0;
                double rightF = x + colW / 2.0;

                // Axis line
                plan.Lines.Add(new LineSeg2(
                    new Pt2(x, beamBotY - stubH - 150),
                    new Pt2(x, beamTopY + stubH + 350),
                    LayerStandards.AxisLine));

                // Axis bubble
                double bubbleR = 4.0 * scale;
                Pt2 bubbleCenter = new Pt2(x, beamTopY + stubH + 350 + bubbleR);
                plan.Circles.Add(new Circle2(bubbleCenter, bubbleR, LayerStandards.AxisLine, filled: false));
                plan.Texts.Add(new TextSpec(bubbleCenter, model.Supports[i].AxisName, titleH, LayerStandards.TextNote, TextAlign2.Center));

                // Column stubs (top & bottom)
                plan.Polylines.Add(new Polyline2(new[]
                {
                    new Pt2(leftF, beamTopY),
                    new Pt2(leftF, beamTopY + stubH),
                    new Pt2(rightF, beamTopY + stubH),
                    new Pt2(rightF, beamTopY)
                }, closed: false, LayerStandards.SupportOutline));

                plan.Polylines.Add(new Polyline2(new[]
                {
                    new Pt2(leftF, beamBotY),
                    new Pt2(leftF, beamBotY - stubH),
                    new Pt2(rightF, beamBotY - stubH),
                    new Pt2(rightF, beamBotY)
                }, closed: false, LayerStandards.SupportOutline));
            }

            // 3. Draw Beam Concrete Outline + Slab hint
            plan.Lines.Add(new LineSeg2(new Pt2(firstLeftFace, beamTopY), new Pt2(lastRightFace, beamTopY), LayerStandards.ConcreteOutline));
            plan.Lines.Add(new LineSeg2(new Pt2(firstLeftFace, beamBotY), new Pt2(lastRightFace, beamBotY), LayerStandards.ConcreteOutline));
            // End vertical faces of outer columns
            plan.Lines.Add(new LineSeg2(new Pt2(firstLeftFace, beamBotY), new Pt2(firstLeftFace, beamTopY), LayerStandards.ConcreteOutline));
            plan.Lines.Add(new LineSeg2(new Pt2(lastRightFace, beamBotY), new Pt2(lastRightFace, beamTopY), LayerStandards.ConcreteOutline));

            if (model.SlabThicknessMm > 0 && model.SlabThicknessMm < h)
            {
                double slabBotY = beamTopY - model.SlabThicknessMm;
                for (int i = 0; i < model.Spans.Count; i++)
                {
                    double xL = axisX[i] + model.Supports[i].ColumnWidthMm / 2.0;
                    double xR = axisX[i + 1] - model.Supports[i + 1].ColumnWidthMm / 2.0;
                    plan.Lines.Add(new LineSeg2(new Pt2(xL, slabBotY), new Pt2(xR, slabBotY), LayerStandards.SupportOutline));
                }
            }

            // 4. Longitudinal Main Rebar (Continuous Top & Bottom)
            int markCounter = 1;
            double topBarY = beamTopY - c - 10; // approximate center of top main bars
            double botBarY = beamBotY + c + 10; // approximate center of bot main bars
            double barStartX = firstLeftFace + c;
            double barEndX = lastRightFace - c;

            // Top continuous bar (Mark 1)
            int topHook = TcvnRebarCatalog.GetDefaultHookLengthMm(model.TopMainDiaMm);
            double topStraightLen = barEndX - barStartX;
            double topTotalLen = Math.Round(topStraightLen + 2 * topHook, 0);
            var topMainSpec = new RebarItemSpec
            {
                ElementName = model.BeamName,
                Mark = markCounter.ToString(),
                DiameterMm = model.TopMainDiaMm,
                Grade = model.MainGrade,
                ShapeCode = RebarShapeCode.HookTwoEnds_21,
                Quantity = model.TopMainCount * model.Quantity,
                SegmentLengthsMm = new[] { (double)topHook, Math.Round(topStraightLen, 0), (double)topHook },
                TotalLengthMm = topTotalLen,
                Note = "Thép chủ trên"
            };
            markCounter++;
            plan.RebarItems.Add(topMainSpec);
            plan.Polylines.Add(new Polyline2(new[]
            {
                new Pt2(barStartX, topBarY - topHook),
                new Pt2(barStartX, topBarY),
                new Pt2(barEndX, topBarY),
                new Pt2(barEndX, topBarY - topHook)
            }, closed: false, LayerStandards.MainRebar, constantWidth: 8.0, rebarData: topMainSpec));

            double midFirstSpanX = (axisX[0] + axisX[1]) / 2.0;
            plan.Texts.Add(new TextSpec(
                new Pt2(midFirstSpanX, topBarY + textH * 1.1),
                $"({topMainSpec.Mark}) {TcvnRebarCatalog.FormatBarLabel(model.TopMainCount, model.TopMainDiaMm, model.UseCadDiameterCode)}",
                textH, LayerStandards.TextNote, TextAlign2.Center));

            // Bottom continuous bar (Mark 2)
            int botHook = TcvnRebarCatalog.GetDefaultHookLengthMm(model.BottomMainDiaMm);
            double botTotalLen = Math.Round(topStraightLen + 2 * botHook, 0);
            var botMainSpec = new RebarItemSpec
            {
                ElementName = model.BeamName,
                Mark = markCounter.ToString(),
                DiameterMm = model.BottomMainDiaMm,
                Grade = model.MainGrade,
                ShapeCode = RebarShapeCode.HookTwoEnds_21,
                Quantity = model.BottomMainCount * model.Quantity,
                SegmentLengthsMm = new[] { (double)botHook, Math.Round(topStraightLen, 0), (double)botHook },
                TotalLengthMm = botTotalLen,
                Note = "Thép chủ dưới"
            };
            markCounter++;
            plan.RebarItems.Add(botMainSpec);
            plan.Polylines.Add(new Polyline2(new[]
            {
                new Pt2(barStartX, botBarY + botHook),
                new Pt2(barStartX, botBarY),
                new Pt2(barEndX, botBarY),
                new Pt2(barEndX, botBarY + botHook)
            }, closed: false, LayerStandards.MainRebar, constantWidth: 8.0, rebarData: botMainSpec));

            plan.Texts.Add(new TextSpec(
                new Pt2(midFirstSpanX, botBarY - textH * 1.6),
                $"({botMainSpec.Mark}) {TcvnRebarCatalog.FormatBarLabel(model.BottomMainCount, model.BottomMainDiaMm, model.UseCadDiameterCode)}",
                textH, LayerStandards.TextNote, TextAlign2.Center));

            // 5. Extra Support & Mid-Span Bars + Stirrups per Span
            double extraTopY = topBarY - 35.0;
            double extraBotY = botBarY + 35.0;

            // 5a. Top Extra at Supports
            for (int s = 0; s < model.Supports.Count; s++)
            {
                double supLeftF = axisX[s] - model.Supports[s].ColumnWidthMm / 2.0;
                double supRightF = axisX[s] + model.Supports[s].ColumnWidthMm / 2.0;

                if (s == 0 && model.Spans[0].TopExtraLeftCount > 0)
                {
                    var sp = model.Spans[0];
                    double clearL = (axisX[1] - model.Supports[1].ColumnWidthMm / 2.0) - supRightF;
                    double cutLen = Math.Ceiling(clearL / 4.0 / 50.0) * 50.0;
                    double hook = TcvnRebarCatalog.GetDefaultHookLengthMm(sp.TopExtraLeftDiaMm);
                    double startX = supLeftF + c;
                    double endX = supRightF + cutLen;
                    double straight = endX - startX;
                    var spec = new RebarItemSpec
                    {
                        ElementName = model.BeamName,
                        Mark = markCounter++.ToString(),
                        DiameterMm = sp.TopExtraLeftDiaMm,
                        Grade = model.MainGrade,
                        ShapeCode = RebarShapeCode.HookOneEnd_11,
                        Quantity = sp.TopExtraLeftCount * model.Quantity,
                        SegmentLengthsMm = new[] { hook, Math.Round(straight, 0) },
                        TotalLengthMm = Math.Round(hook + straight, 0),
                        Note = $"Gia cường gối {model.Supports[s].AxisName}"
                    };
                    plan.RebarItems.Add(spec);
                    plan.Polylines.Add(new Polyline2(new[]
                    {
                        new Pt2(startX, extraTopY - hook),
                        new Pt2(startX, extraTopY),
                        new Pt2(endX, extraTopY)
                    }, false, LayerStandards.MainRebar, 6.0, spec));
                    plan.Texts.Add(new TextSpec(
                        new Pt2((supRightF + endX) / 2.0, extraTopY - textH * 1.4),
                        $"({spec.Mark}) {TcvnRebarCatalog.FormatBarLabel(sp.TopExtraLeftCount, sp.TopExtraLeftDiaMm, model.UseCadDiameterCode)}",
                        textH, LayerStandards.TextNote, TextAlign2.Center));
                }
                else if (s == model.Supports.Count - 1 && model.Spans[model.Spans.Count - 1].TopExtraRightCount > 0)
                {
                    var sp = model.Spans[model.Spans.Count - 1];
                    double clearL = supLeftF - (axisX[axisX.Length - 2] + model.Supports[model.Supports.Count - 2].ColumnWidthMm / 2.0);
                    double cutLen = Math.Ceiling(clearL / 4.0 / 50.0) * 50.0;
                    double hook = TcvnRebarCatalog.GetDefaultHookLengthMm(sp.TopExtraRightDiaMm);
                    double startX = supLeftF - cutLen;
                    double endX = supRightF - c;
                    double straight = endX - startX;
                    var spec = new RebarItemSpec
                    {
                        ElementName = model.BeamName,
                        Mark = markCounter++.ToString(),
                        DiameterMm = sp.TopExtraRightDiaMm,
                        Grade = model.MainGrade,
                        ShapeCode = RebarShapeCode.HookOneEnd_11,
                        Quantity = sp.TopExtraRightCount * model.Quantity,
                        SegmentLengthsMm = new[] { Math.Round(straight, 0), hook },
                        TotalLengthMm = Math.Round(hook + straight, 0),
                        Note = $"Gia cường gối {model.Supports[s].AxisName}"
                    };
                    plan.RebarItems.Add(spec);
                    plan.Polylines.Add(new Polyline2(new[]
                    {
                        new Pt2(startX, extraTopY),
                        new Pt2(endX, extraTopY),
                        new Pt2(endX, extraTopY - hook)
                    }, false, LayerStandards.MainRebar, 6.0, spec));
                    plan.Texts.Add(new TextSpec(
                        new Pt2((startX + supLeftF) / 2.0, extraTopY - textH * 1.4),
                        $"({spec.Mark}) {TcvnRebarCatalog.FormatBarLabel(sp.TopExtraRightCount, sp.TopExtraRightDiaMm, model.UseCadDiameterCode)}",
                        textH, LayerStandards.TextNote, TextAlign2.Center));
                }
                else if (s > 0 && s < model.Supports.Count - 1)
                {
                    // Interior support: take max of right-extra of left span and left-extra of right span
                    var leftSp = model.Spans[s - 1];
                    var rightSp = model.Spans[s];
                    int count = Math.Max(leftSp.TopExtraRightCount, rightSp.TopExtraLeftCount);
                    int dia = Math.Max(leftSp.TopExtraRightDiaMm, rightSp.TopExtraLeftDiaMm);
                    if (count > 0)
                    {
                        double clearLeft = supLeftF - (axisX[s - 1] + model.Supports[s - 1].ColumnWidthMm / 2.0);
                        double clearRight = (axisX[s + 1] - model.Supports[s + 1].ColumnWidthMm / 2.0) - supRightF;
                        double ext = Math.Ceiling(Math.Max(clearLeft, clearRight) / 4.0 / 50.0) * 50.0;
                        double startX = supLeftF - ext;
                        double endX = supRightF + ext;
                        double len = Math.Round(endX - startX, 0);
                        var spec = new RebarItemSpec
                        {
                            ElementName = model.BeamName,
                            Mark = markCounter++.ToString(),
                            DiameterMm = dia,
                            Grade = model.MainGrade,
                            ShapeCode = RebarShapeCode.Straight_01,
                            Quantity = count * model.Quantity,
                            SegmentLengthsMm = new[] { len },
                            TotalLengthMm = len,
                            Note = $"Gia cường gối {model.Supports[s].AxisName}"
                        };
                        plan.RebarItems.Add(spec);
                        plan.Polylines.Add(new Polyline2(new[]
                        {
                            new Pt2(startX, extraTopY),
                            new Pt2(endX, extraTopY)
                        }, false, LayerStandards.MainRebar, 6.0, spec));
                        plan.Texts.Add(new TextSpec(
                            new Pt2(axisX[s], extraTopY - textH * 1.4),
                            $"({spec.Mark}) {TcvnRebarCatalog.FormatBarLabel(count, dia, model.UseCadDiameterCode)}",
                            textH, LayerStandards.TextNote, TextAlign2.Center));
                    }
                }
            }

            // 5b. Bottom Extra Mid-Span + Stirrups + Dimensions per Span
            for (int i = 0; i < model.Spans.Count; i++)
            {
                var sp = model.Spans[i];
                double leftF = axisX[i] + model.Supports[i].ColumnWidthMm / 2.0;
                double rightF = axisX[i + 1] - model.Supports[i + 1].ColumnWidthMm / 2.0;
                double clearL = rightF - leftF;
                double midX = (leftF + rightF) / 2.0;

                if (sp.BottomExtraMidCount > 0)
                {
                    double cutOffset = Math.Ceiling(clearL * 0.15 / 50.0) * 50.0;
                    double startX = leftF + cutOffset;
                    double endX = rightF - cutOffset;
                    double len = Math.Round(endX - startX, 0);
                    var spec = new RebarItemSpec
                    {
                        ElementName = model.BeamName,
                        Mark = markCounter++.ToString(),
                        DiameterMm = sp.BottomExtraMidDiaMm,
                        Grade = model.MainGrade,
                        ShapeCode = RebarShapeCode.Straight_01,
                        Quantity = sp.BottomExtraMidCount * model.Quantity,
                        SegmentLengthsMm = new[] { len },
                        TotalLengthMm = len,
                        Note = $"Gia cường nhịp {i + 1}"
                    };
                    plan.RebarItems.Add(spec);
                    plan.Polylines.Add(new Polyline2(new[]
                    {
                        new Pt2(startX, extraBotY),
                        new Pt2(endX, extraBotY)
                    }, false, LayerStandards.MainRebar, 6.0, spec));
                    plan.Texts.Add(new TextSpec(
                        new Pt2(midX, extraBotY + textH * 0.9),
                        $"({spec.Mark}) {TcvnRebarCatalog.FormatBarLabel(sp.BottomExtraMidCount, sp.BottomExtraMidDiaMm, model.UseCadDiameterCode)}",
                        textH, LayerStandards.TextNote, TextAlign2.Center));
                }

                // Stirrup distribution: support zone = L/4 each side, mid zone = L/2
                double zoneSupport = clearL / 4.0;
                int countSupportEach = (int)Math.Floor((zoneSupport - 50.0) / sp.StirrupSpacingSupportMm) + 1;
                double midZoneLen = Math.Max(0, clearL - 2 * zoneSupport);
                int countMid = midZoneLen > 0 ? (int)Math.Floor(midZoneLen / sp.StirrupSpacingMidMm) + 1 : 0;
                int totalStirrups = Math.Max(2, 2 * countSupportEach + countMid);

                double stirrupW = b - 2 * c;
                double stirrupH = h - 2 * c;
                double stirrupHook = TcvnRebarCatalog.GetStirrupHookLengthMm(sp.StirrupDiaMm);
                double stirrupCutLen = Math.Round(2 * (stirrupW + stirrupH) + 2 * stirrupHook, 0);

                var stirrupSpec = new RebarItemSpec
                {
                    ElementName = model.BeamName,
                    Mark = markCounter++.ToString(),
                    DiameterMm = sp.StirrupDiaMm,
                    Grade = model.StirrupGrade,
                    ShapeCode = RebarShapeCode.ClosedStirrup_51,
                    Quantity = totalStirrups * model.Quantity * (sp.StirrupLegs >= 4 ? 2 : 1),
                    SegmentLengthsMm = new[] { stirrupW, stirrupH, stirrupW, stirrupH, stirrupHook },
                    TotalLengthMm = stirrupCutLen,
                    Note = $"Đai nhịp {i + 1}"
                };
                plan.RebarItems.Add(stirrupSpec);

                // Draw representative stirrup lines in elevation
                double stTop = topBarY;
                double stBot = botBarY;
                for (double x = leftF + 50; x <= leftF + zoneSupport; x += sp.StirrupSpacingSupportMm)
                {
                    plan.Lines.Add(new LineSeg2(new Pt2(x, stBot), new Pt2(x, stTop), LayerStandards.StirrupRebar));
                }
                for (double x = rightF - 50; x >= rightF - zoneSupport; x -= sp.StirrupSpacingSupportMm)
                {
                    plan.Lines.Add(new LineSeg2(new Pt2(x, stBot), new Pt2(x, stTop), LayerStandards.StirrupRebar));
                }
                for (double x = leftF + zoneSupport + sp.StirrupSpacingMidMm; x < rightF - zoneSupport; x += sp.StirrupSpacingMidMm)
                {
                    plan.Lines.Add(new LineSeg2(new Pt2(x, stBot), new Pt2(x, stTop), LayerStandards.StirrupRebar));
                }

                // Stirrup label below beam
                plan.Texts.Add(new TextSpec(
                    new Pt2(midX, beamBotY - textH * 2.2),
                    $"({stirrupSpec.Mark}) {TcvnRebarCatalog.FormatStirrupLabel(sp.StirrupDiaMm, sp.StirrupSpacingSupportMm, sp.StirrupSpacingMidMm, model.UseCadDiameterCode)}",
                    textH, LayerStandards.TextNote, TextAlign2.Center));

                // Span Axis Dimension
                plan.Dims.Add(new DimSpec(
                    new Pt2(axisX[i], beamTopY + stubH + 150),
                    new Pt2(axisX[i + 1], beamTopY + stubH + 150),
                    new Pt2(midX, beamTopY + stubH + 220),
                    LayerStandards.Dimension));
            }

            // Elevation title
            plan.Texts.Add(new TextSpec(
                new Pt2((firstLeftFace + lastRightFace) / 2.0, beamBotY - stubH - 300),
                $"MẶT ĐỨNG DẦM {model.BeamName} ({(int)b}x{(int)h})",
                titleH, LayerStandards.TextNote, TextAlign2.Center));

            // 6. Cross-Sections: 1-1 (Support) and 2-2 (Mid-span)
            double secBaseX = lastRightFace + Math.Max(800.0, b * 3.0);
            double secBaseY = origin.Y;

            // Section 1-1 (at Support 1/2)
            var sec1Span = model.Spans[0];
            int sec1TopExtraCount = model.Spans.Count > 1
                ? Math.Max(sec1Span.TopExtraRightCount, model.Spans[1].TopExtraLeftCount)
                : sec1Span.TopExtraLeftCount;
            int sec1TopExtraDia = model.Spans.Count > 1
                ? Math.Max(sec1Span.TopExtraRightDiaMm, model.Spans[1].TopExtraLeftDiaMm)
                : sec1Span.TopExtraLeftDiaMm;

            BuildCrossSection(
                plan, model, new Pt2(secBaseX, secBaseY),
                title: "MẶT CẮT 1-1 (GỐI)",
                topMainCount: model.TopMainCount, topMainDia: model.TopMainDiaMm,
                topExtraCount: sec1TopExtraCount, topExtraDia: sec1TopExtraDia,
                botMainCount: model.BottomMainCount, botMainDia: model.BottomMainDiaMm,
                botExtraCount: 0, botExtraDia: 0,
                stirrupDia: sec1Span.StirrupDiaMm,
                stirrupSpacing: sec1Span.StirrupSpacingSupportMm,
                stirrupLegs: sec1Span.StirrupLegs,
                textH: textH, titleH: titleH);

            // Section 2-2 (at Mid-span 1)
            double sec2BaseX = secBaseX + b + Math.Max(900.0, b * 3.5);
            BuildCrossSection(
                plan, model, new Pt2(sec2BaseX, secBaseY),
                title: "MẶT CẮT 2-2 (NHỊP)",
                topMainCount: model.TopMainCount, topMainDia: model.TopMainDiaMm,
                topExtraCount: 0, topExtraDia: 0,
                botMainCount: model.BottomMainCount, botMainDia: model.BottomMainDiaMm,
                botExtraCount: sec1Span.BottomExtraMidCount, botExtraDia: sec1Span.BottomExtraMidDiaMm,
                stirrupDia: sec1Span.StirrupDiaMm,
                stirrupSpacing: sec1Span.StirrupSpacingMidMm,
                stirrupLegs: sec1Span.StirrupLegs,
                textH: textH, titleH: titleH);

            return plan;
        }

        private static void BuildCrossSection(
            BeamDrawingPlan plan,
            BeamModel model,
            Pt2 botLeft,
            string title,
            int topMainCount, int topMainDia,
            int topExtraCount, int topExtraDia,
            int botMainCount, int botMainDia,
            int botExtraCount, int botExtraDia,
            int stirrupDia, int stirrupSpacing, int stirrupLegs,
            double textH, double titleH)
        {
            double b = model.WidthMm;
            double h = model.HeightMm;
            double c = model.CoverMm;

            // Concrete outline
            plan.Polylines.Add(new Polyline2(new[]
            {
                botLeft,
                botLeft.Offset(b, 0),
                botLeft.Offset(b, h),
                botLeft.Offset(0, h)
            }, closed: true, LayerStandards.ConcreteOutline));

            // Stirrup outline
            double sx0 = botLeft.X + c;
            double sy0 = botLeft.Y + c;
            double sx1 = botLeft.X + b - c;
            double sy1 = botLeft.Y + h - c;
            plan.Polylines.Add(new Polyline2(new[]
            {
                new Pt2(sx0, sy0),
                new Pt2(sx1, sy0),
                new Pt2(sx1, sy1),
                new Pt2(sx0, sy1)
            }, closed: true, LayerStandards.StirrupRebar, constantWidth: 3.0));

            // 135-deg stirrup hook at top-right corner
            double hookLen = Math.Max(25.0, stirrupDia * 3.0);
            plan.Lines.Add(new LineSeg2(new Pt2(sx1, sy1), new Pt2(sx1 - hookLen * 0.7, sy1 - hookLen * 0.7), LayerStandards.StirrupRebar));

            // Top bars (Layer 1: main, Layer 2: extra if present)
            double topY1 = sy1 - stirrupDia - topMainDia / 2.0;
            PlaceBarRow(plan, sx0 + stirrupDia + topMainDia / 2.0, sx1 - stirrupDia - topMainDia / 2.0, topY1, topMainCount, topMainDia);
            if (topExtraCount > 0)
            {
                double topY2 = topY1 - Math.Max(30.0, topMainDia) - topExtraDia;
                PlaceBarRow(plan, sx0 + stirrupDia + topExtraDia / 2.0, sx1 - stirrupDia - topExtraDia / 2.0, topY2, topExtraCount, topExtraDia);
            }

            // Bottom bars (Layer 1: main, Layer 2: extra if present)
            double botY1 = sy0 + stirrupDia + botMainDia / 2.0;
            PlaceBarRow(plan, sx0 + stirrupDia + botMainDia / 2.0, sx1 - stirrupDia - botMainDia / 2.0, botY1, botMainCount, botMainDia);
            if (botExtraCount > 0)
            {
                double botY2 = botY1 + Math.Max(30.0, botMainDia) + botExtraDia;
                PlaceBarRow(plan, sx0 + stirrupDia + botExtraDia / 2.0, sx1 - stirrupDia - botExtraDia / 2.0, botY2, botExtraCount, botExtraDia);
            }

            // Side bars (thép giá) if any
            if (model.SideBarCountPerFace > 0)
            {
                double spanY = topY1 - botY1;
                double stepY = spanY / (model.SideBarCountPerFace + 1);
                for (int k = 1; k <= model.SideBarCountPerFace; k++)
                {
                    double y = botY1 + k * stepY;
                    plan.Circles.Add(new Circle2(new Pt2(sx0 + stirrupDia + model.SideBarDiaMm / 2.0, y), model.SideBarDiaMm / 2.0, LayerStandards.MainRebar, true));
                    plan.Circles.Add(new Circle2(new Pt2(sx1 - stirrupDia - model.SideBarDiaMm / 2.0, y), model.SideBarDiaMm / 2.0, LayerStandards.MainRebar, true));
                }
            }

            // Inner stirrup for 4-leg stirrup
            if (stirrupLegs >= 4 && topMainCount >= 4)
            {
                double innerX0 = botLeft.X + b * 0.3;
                double innerX1 = botLeft.X + b * 0.7;
                plan.Polylines.Add(new Polyline2(new[]
                {
                    new Pt2(innerX0, sy0 + 2),
                    new Pt2(innerX1, sy0 + 2),
                    new Pt2(innerX1, sy1 - 2),
                    new Pt2(innerX0, sy1 - 2)
                }, closed: true, LayerStandards.StirrupRebar, constantWidth: 2.0));
            }

            // Dimensions (Width b & Height h)
            plan.Dims.Add(new DimSpec(botLeft, botLeft.Offset(b, 0), botLeft.Offset(b / 2.0, -120.0), LayerStandards.Dimension));
            plan.Dims.Add(new DimSpec(botLeft, botLeft.Offset(0, h), botLeft.Offset(-120.0, h / 2.0), LayerStandards.Dimension));

            // Callout labels
            string topText = TcvnRebarCatalog.FormatBarLabel(topMainCount, topMainDia, model.UseCadDiameterCode);
            if (topExtraCount > 0)
            {
                topText += " + " + TcvnRebarCatalog.FormatBarLabel(topExtraCount, topExtraDia, model.UseCadDiameterCode);
            }
            string botText = TcvnRebarCatalog.FormatBarLabel(botMainCount, botMainDia, model.UseCadDiameterCode);
            if (botExtraCount > 0)
            {
                botText += " + " + TcvnRebarCatalog.FormatBarLabel(botExtraCount, botExtraDia, model.UseCadDiameterCode);
            }
            string stText = TcvnRebarCatalog.FormatStirrupLabel(stirrupDia, stirrupSpacing, stirrupSpacing, model.UseCadDiameterCode);

            plan.Texts.Add(new TextSpec(botLeft.Offset(b / 2.0, h + textH * 1.8), topText, textH, LayerStandards.TextNote, TextAlign2.Center));
            plan.Texts.Add(new TextSpec(botLeft.Offset(b / 2.0, -240.0), botText, textH, LayerStandards.TextNote, TextAlign2.Center));
            plan.Texts.Add(new TextSpec(botLeft.Offset(b + 80.0, h / 2.0), stText, textH, LayerStandards.TextNote, TextAlign2.Left));
            plan.Texts.Add(new TextSpec(botLeft.Offset(b / 2.0, -380.0), title, titleH, LayerStandards.TextNote, TextAlign2.Center));
        }

        private static void PlaceBarRow(BeamDrawingPlan plan, double xLeft, double xRight, double y, int count, int diaMm)
        {
            if (count <= 0) return;
            double r = diaMm / 2.0;
            if (count == 1)
            {
                plan.Circles.Add(new Circle2(new Pt2((xLeft + xRight) / 2.0, y), r, LayerStandards.MainRebar, filled: true));
                return;
            }
            double step = (xRight - xLeft) / (count - 1);
            for (int i = 0; i < count; i++)
            {
                plan.Circles.Add(new Circle2(new Pt2(xLeft + i * step, y), r, LayerStandards.MainRebar, filled: true));
            }
        }
    }
}
