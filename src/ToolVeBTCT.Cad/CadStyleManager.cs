using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using System;

namespace ToolVeBTCT.Cad
{
    public static class CadStyleManager
    {
        public const string DefaultTextStyleName = "BTCT-TCVN";

        public static void EnsureLayers(Database db, Transaction tr)
        {
            var lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            var ltt = (LinetypeTable)tr.GetObject(db.LinetypeTableId, OpenMode.ForRead);

            foreach (var def in Core.LayerStandards.AllLayers)
            {
                if (lt.Has(def.Name))
                {
                    continue;
                }

                lt.UpgradeOpen();
                var ltr = new LayerTableRecord
                {
                    Name = def.Name,
                    Color = Color.FromColorIndex(ColorMethod.ByAci, def.ColorIndex),
                    LineWeight = ToLineWeight(def.LineweightHundredthsMm)
                };

                if (!string.Equals(def.Linetype, "Continuous", StringComparison.OrdinalIgnoreCase))
                {
                    if (!ltt.Has(def.Linetype))
                    {
                        try
                        {
                            db.LoadLineTypeFile(def.Linetype, "acadiso.lin");
                        }
                        catch
                        {
                            // Fallback to Continuous if acadiso.lin is unavailable
                        }
                    }

                    if (ltt.Has(def.Linetype))
                    {
                        ltr.LinetypeObjectId = ltt[def.Linetype];
                    }
                }

                lt.Add(ltr);
                tr.AddNewlyCreatedDBObject(ltr, true);
            }
        }

        public static ObjectId EnsureTextStyle(Database db, Transaction tr, string styleName = DefaultTextStyleName)
        {
            var tst = (TextStyleTable)tr.GetObject(db.TextStyleTableId, OpenMode.ForRead);
            if (tst.Has(styleName))
            {
                return tst[styleName];
            }

            tst.UpgradeOpen();
            var tstr = new TextStyleTableRecord
            {
                Name = styleName,
                FileName = "arial.ttf",
                XScale = 0.85
            };
            ObjectId id = tst.Add(tstr);
            tr.AddNewlyCreatedDBObject(tstr, true);
            return id;
        }

        public static ObjectId EnsureDimStyle(Database db, Transaction tr, int scaleDenominator, ObjectId textStyleId)
        {
            string dimName = $"BTCT-1-{scaleDenominator}";
            var dst = (DimStyleTable)tr.GetObject(db.DimStyleTableId, OpenMode.ForRead);
            if (dst.Has(dimName))
            {
                return dst[dimName];
            }

            dst.UpgradeOpen();
            var dstr = new DimStyleTableRecord
            {
                Name = dimName,
                Dimscale = Math.Max(1.0, scaleDenominator),
                Dimtxt = 2.5,
                Dimasz = 2.0,
                Dimexe = 1.5,
                Dimexo = 1.5,
                Dimgap = 1.0,
                Dimdec = 0,
                Dimtad = 1,
                Dimtih = false,
                Dimtoh = false,
                Dimtxsty = textStyleId,
                Dimclrd = Color.FromColorIndex(ColorMethod.ByAci, 2),
                Dimclre = Color.FromColorIndex(ColorMethod.ByAci, 2),
                Dimclrt = Color.FromColorIndex(ColorMethod.ByAci, 7)
            };

            ObjectId id = dst.Add(dstr);
            tr.AddNewlyCreatedDBObject(dstr, true);
            return id;
        }

        private static LineWeight ToLineWeight(int hundredthsMm)
        {
            return hundredthsMm switch
            {
                <= 13 => LineWeight.LineWeight013,
                <= 15 => LineWeight.LineWeight015,
                <= 18 => LineWeight.LineWeight018,
                <= 25 => LineWeight.LineWeight025,
                <= 30 => LineWeight.LineWeight030,
                <= 35 => LineWeight.LineWeight035,
                <= 50 => LineWeight.LineWeight050,
                _ => LineWeight.LineWeight030
            };
        }
    }
}
