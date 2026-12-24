using System;
using System.Collections.Generic;

namespace ToolVeBTCT.Core
{
    public readonly struct Pt2 : IEquatable<Pt2>
    {
        public double X { get; }
        public double Y { get; }

        public Pt2(double x, double y)
        {
            X = x;
            Y = y;
        }

        public Pt2 Offset(double dx, double dy) => new Pt2(X + dx, Y + dy);

        public double DistanceTo(Pt2 other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public bool Equals(Pt2 other) => Math.Abs(X - other.X) < 1e-6 && Math.Abs(Y - other.Y) < 1e-6;
        public override bool Equals(object? obj) => obj is Pt2 other && Equals(other);
        public override int GetHashCode()
        {
            unchecked
            {
                return (Math.Round(X, 4).GetHashCode() * 397) ^ Math.Round(Y, 4).GetHashCode();
            }
        }
        public override string ToString() => $"({X:0.##}, {Y:0.##})";
    }

    public sealed class LineSeg2
    {
        public Pt2 Start { get; }
        public Pt2 End { get; }
        public string Layer { get; }

        public LineSeg2(Pt2 start, Pt2 end, string layer)
        {
            Start = start;
            End = end;
            Layer = layer;
        }
    }

    public sealed class Polyline2
    {
        public List<Pt2> Points { get; }
        public bool Closed { get; }
        public string Layer { get; }
        public double ConstantWidth { get; }
        public RebarItemSpec? RebarData { get; }

        public Polyline2(IEnumerable<Pt2> points, bool closed, string layer, double constantWidth = 0.0, RebarItemSpec? rebarData = null)
        {
            Points = new List<Pt2>(points);
            Closed = closed;
            Layer = layer;
            ConstantWidth = constantWidth;
            RebarData = rebarData;
        }
    }

    public sealed class Circle2
    {
        public Pt2 Center { get; }
        public double Radius { get; }
        public string Layer { get; }
        public bool Filled { get; }

        public Circle2(Pt2 center, double radius, string layer, bool filled = true)
        {
            Center = center;
            Radius = radius;
            Layer = layer;
            Filled = filled;
        }
    }

    public enum TextAlign2
    {
        Left,
        Center,
        Right
    }

    public sealed class TextSpec
    {
        public Pt2 Position { get; }
        public string Content { get; }
        public double Height { get; }
        public string Layer { get; }
        public TextAlign2 Align { get; }
        public double RotationRad { get; }

        public TextSpec(Pt2 position, string content, double height, string layer, TextAlign2 align = TextAlign2.Left, double rotationRad = 0.0)
        {
            Position = position;
            Content = content;
            Height = height;
            Layer = layer;
            Align = align;
            RotationRad = rotationRad;
        }
    }

    public sealed class DimSpec
    {
        public Pt2 P1 { get; }
        public Pt2 P2 { get; }
        public Pt2 DimLinePoint { get; }
        public string Layer { get; }
        public string? TextOverride { get; }

        public DimSpec(Pt2 p1, Pt2 p2, Pt2 dimLinePoint, string layer, string? textOverride = null)
        {
            P1 = p1;
            P2 = p2;
            DimLinePoint = dimLinePoint;
            Layer = layer;
            TextOverride = textOverride;
        }
    }

    public enum RebarShapeCode
    {
        Straight_01 = 1,
        HookOneEnd_11 = 11,
        HookTwoEnds_21 = 21,
        ClosedStirrup_51 = 51,
        Crosstie_52 = 52
    }

    /// <summary>
    /// Metadata attached via XData (TOOL_BTCT_REBAR) for Module 5 (TKCT - Rebar Schedule).
    /// </summary>
    public sealed class RebarItemSpec
    {
        public string ElementName { get; set; } = string.Empty;
        public string Mark { get; set; } = "1";
        public int DiameterMm { get; set; }
        public RebarGrade Grade { get; set; } = RebarGrade.CB400V;
        public RebarShapeCode ShapeCode { get; set; } = RebarShapeCode.Straight_01;
        public int Quantity { get; set; }
        public double[] SegmentLengthsMm { get; set; } = Array.Empty<double>();
        public double TotalLengthMm { get; set; }
        public string Note { get; set; } = string.Empty;

        public string SerializeXDataPayload()
        {
            string segs = string.Join(",", SegmentLengthsMm);
            return $"{ElementName}|{Mark}|{DiameterMm}|{Grade}|{(int)ShapeCode}|{Quantity}|{TotalLengthMm:0}|{segs}|{Note}";
        }

        public static bool TryDeserializeXDataPayload(string payload, out RebarItemSpec? spec)
        {
            spec = null;
            if (string.IsNullOrWhiteSpace(payload))
            {
                return false;
            }
            string[] parts = payload.Split('|');
            if (parts.Length < 8)
            {
                return false;
            }
            if (!int.TryParse(parts[2], out int dia)) return false;
            if (!Enum.TryParse(parts[3], out RebarGrade grade)) grade = RebarGrade.CB400V;
            if (!int.TryParse(parts[4], out int shapeInt)) shapeInt = 1;
            if (!int.TryParse(parts[5], out int qty)) return false;
            if (!double.TryParse(parts[6], out double totalLen)) return false;

            var segList = new List<double>();
            if (!string.IsNullOrWhiteSpace(parts[7]))
            {
                foreach (string s in parts[7].Split(','))
                {
                    if (double.TryParse(s, out double val))
                    {
                        segList.Add(val);
                    }
                }
            }

            spec = new RebarItemSpec
            {
                ElementName = parts[0],
                Mark = parts[1],
                DiameterMm = dia,
                Grade = grade,
                ShapeCode = (RebarShapeCode)shapeInt,
                Quantity = qty,
                TotalLengthMm = totalLen,
                SegmentLengthsMm = segList.ToArray(),
                Note = parts.Length > 8 ? parts[8] : string.Empty
            };
            return true;
        }
    }
}
