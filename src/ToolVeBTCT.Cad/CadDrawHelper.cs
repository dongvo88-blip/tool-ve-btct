using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using System;
using ToolVeBTCT.Core;

namespace ToolVeBTCT.Cad
{
    public static class CadDrawHelper
    {
        public static void DrawPlan(
            Database db,
            Transaction tr,
            BlockTableRecord btr,
            BeamDrawingPlan plan,
            int scaleDenominator)
        {
            CadStyleManager.EnsureLayers(db, tr);
            ObjectId textStyleId = CadStyleManager.EnsureTextStyle(db, tr);
            ObjectId dimStyleId = CadStyleManager.EnsureDimStyle(db, tr, scaleDenominator, textStyleId);
            RebarXDataService.EnsureRegApp(db, tr);

            // 1. Lines
            foreach (var l in plan.Lines)
            {
                var line = new Line(new Point3d(l.Start.X, l.Start.Y, 0), new Point3d(l.End.X, l.End.Y, 0))
                {
                    Layer = l.Layer
                };
                btr.AppendEntity(line);
                tr.AddNewlyCreatedDBObject(line, true);
            }

            // 2. Polylines (+ Rebar XData)
            foreach (var p in plan.Polylines)
            {
                if (p.Points.Count < 2) continue;
                var pl = new Polyline(p.Points.Count)
                {
                    Layer = p.Layer,
                    Closed = p.Closed
                };
                for (int i = 0; i < p.Points.Count; i++)
                {
                    pl.AddVertexAt(i, new Point2d(p.Points[i].X, p.Points[i].Y), 0, p.ConstantWidth, p.ConstantWidth);
                }
                btr.AppendEntity(pl);
                tr.AddNewlyCreatedDBObject(pl, true);

                if (p.RebarData != null)
                {
                    RebarXDataService.Attach(pl, p.RebarData, db, tr);
                }
            }

            // 3. Circles (+ Solid hatch if filled)
            foreach (var c in plan.Circles)
            {
                var circle = new Circle(new Point3d(c.Center.X, c.Center.Y, 0), Vector3d.ZAxis, c.Radius)
                {
                    Layer = c.Layer
                };
                ObjectId cid = btr.AppendEntity(circle);
                tr.AddNewlyCreatedDBObject(circle, true);

                if (c.Filled)
                {
                    var hatch = new Hatch
                    {
                        Layer = c.Layer
                    };
                    btr.AppendEntity(hatch);
                    tr.AddNewlyCreatedDBObject(hatch, true);
                    hatch.SetHatchPattern(HatchPatternType.PreDefined, "SOLID");
                    hatch.Associative = true;
                    hatch.AppendLoop(HatchLoopTypes.Outermost, new ObjectIdCollection { cid });
                    hatch.EvaluateHatch(true);
                }
            }

            // 4. Texts
            foreach (var t in plan.Texts)
            {
                var txt = new DBText
                {
                    TextString = t.Content,
                    Height = t.Height,
                    Layer = t.Layer,
                    TextStyleId = textStyleId,
                    Rotation = t.RotationRad
                };

                var pt = new Point3d(t.Position.X, t.Position.Y, 0);
                switch (t.Align)
                {
                    case TextAlign2.Center:
                        txt.HorizontalMode = TextHorizontalMode.TextCenter;
                        txt.VerticalMode = TextVerticalMode.TextVerticalMid;
                        txt.AlignmentPoint = pt;
                        break;
                    case TextAlign2.Right:
                        txt.HorizontalMode = TextHorizontalMode.TextRight;
                        txt.VerticalMode = TextVerticalMode.TextBase;
                        txt.AlignmentPoint = pt;
                        break;
                    default:
                        txt.Position = pt;
                        break;
                }

                btr.AppendEntity(txt);
                tr.AddNewlyCreatedDBObject(txt, true);
            }

            // 5. Dimensions
            foreach (var d in plan.Dims)
            {
                double dx = d.P2.X - d.P1.X;
                double dy = d.P2.Y - d.P1.Y;
                double angle = Math.Atan2(dy, dx);

                var dim = new RotatedDimension(
                    angle,
                    new Point3d(d.P1.X, d.P1.Y, 0),
                    new Point3d(d.P2.X, d.P2.Y, 0),
                    new Point3d(d.DimLinePoint.X, d.DimLinePoint.Y, 0),
                    d.TextOverride ?? string.Empty,
                    dimStyleId)
                {
                    Layer = d.Layer
                };

                btr.AppendEntity(dim);
                tr.AddNewlyCreatedDBObject(dim, true);
            }
        }
    }
}
