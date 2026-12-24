using System;
using System.Linq;
using ToolVeBTCT.Core;
using Xunit;

namespace ToolVeBTCT.Tests
{
    public class BeamEngineTests
    {
        [Theory]
        [InlineData(6, 0.222)]
        [InlineData(8, 0.395)]
        [InlineData(10, 0.617)]
        [InlineData(12, 0.888)]
        [InlineData(16, 1.578)]
        [InlineData(20, 2.466)]
        [InlineData(25, 3.853)]
        public void Catalog_UnitWeight_MatchesTcvnStandard(int diaMm, double expectedKgPerM)
        {
            Assert.Equal(expectedKgPerM, TcvnRebarCatalog.GetUnitWeightKgPerM(diaMm), 3);
        }

        [Fact]
        public void RebarXData_RoundTripSerialization_PreservesAllFields()
        {
            var original = new RebarItemSpec
            {
                ElementName = "D1",
                Mark = "3",
                DiameterMm = 18,
                Grade = RebarGrade.CB400V,
                ShapeCode = RebarShapeCode.HookOneEnd_11,
                Quantity = 4,
                SegmentLengthsMm = new double[] { 200, 1450 },
                TotalLengthMm = 1650,
                Note = "Gia cường gối 1"
            };

            string payload = original.SerializeXDataPayload();
            bool ok = RebarItemSpec.TryDeserializeXDataPayload(payload, out var parsed);

            Assert.True(ok);
            Assert.NotNull(parsed);
            Assert.Equal(original.ElementName, parsed!.ElementName);
            Assert.Equal(original.Mark, parsed.Mark);
            Assert.Equal(original.DiameterMm, parsed.DiameterMm);
            Assert.Equal(original.Grade, parsed.Grade);
            Assert.Equal(original.ShapeCode, parsed.ShapeCode);
            Assert.Equal(original.Quantity, parsed.Quantity);
            Assert.Equal(original.TotalLengthMm, parsed.TotalLengthMm);
            Assert.Equal(original.SegmentLengthsMm, parsed.SegmentLengthsMm);
            Assert.Equal(original.Note, parsed.Note);
        }

        [Fact]
        public void BeamGeometryEngine_Default2Span_GeneratesElevationSectionsAndRebarItems()
        {
            var model = BeamModel.CreateDefault2Span();
            var plan = BeamGeometryEngine.Build(model, new Pt2(1000, 2000));

            Assert.NotEmpty(plan.Lines);
            Assert.NotEmpty(plan.Polylines);
            Assert.NotEmpty(plan.Circles);
            Assert.NotEmpty(plan.Texts);
            Assert.NotEmpty(plan.Dims);
            Assert.NotEmpty(plan.RebarItems);

            // Expect at least: TopMain, BotMain, 3 SupportTopExtras, 2 MidBotExtras, 2 Stirrups = 9 marks
            Assert.True(plan.RebarItems.Count >= 9);
            Assert.All(plan.RebarItems, item =>
            {
                Assert.True(item.Quantity > 0);
                Assert.True(item.TotalLengthMm > 0);
                Assert.Equal("D1", item.ElementName);
            });

            // Check that stirrup total weight is positive
            double totalKg = plan.RebarItems.Sum(r =>
                TcvnRebarCatalog.GetTotalWeightKg(r.DiameterMm, r.TotalLengthMm, r.Quantity));
            Assert.True(totalKg > 100.0);
        }

        [Fact]
        public void BeamModel_Validate_RejectsInvalidDimensions()
        {
            var model = BeamModel.CreateDefault2Span();
            model.WidthMm = 100; // below 150mm minimum
            Assert.False(model.Validate(out string err));
            Assert.Contains("150", err);
        }

        [Fact]
        public void BeamGeometryEngine_DeepBeamWithSideBars_DrawsSideBarsInSections()
        {
            var model = BeamModel.CreateDefault2Span();
            model.HeightMm = 800;
            model.SideBarCountPerFace = 2;
            model.SideBarDiaMm = 12;

            var plan = BeamGeometryEngine.Build(model, new Pt2(0, 0));

            // Side bars have radius = 6mm in sections (2 sections * 2 faces * 2 bars = 8 circles with r=6)
            int sideBarCircles = plan.Circles.Count(c => Math.Abs(c.Radius - 6.0) < 1e-6 && c.Filled);
            Assert.Equal(8, sideBarCircles);
        }
    }
}
