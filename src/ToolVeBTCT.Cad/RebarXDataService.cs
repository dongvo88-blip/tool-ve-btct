using Autodesk.AutoCAD.DatabaseServices;
using ToolVeBTCT.Core;

namespace ToolVeBTCT.Cad
{
    public static class RebarXDataService
    {
        public const string RegAppName = "TOOL_BTCT_REBAR";

        public static void EnsureRegApp(Database db, Transaction tr)
        {
            var rat = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead);
            if (rat.Has(RegAppName))
            {
                return;
            }

            rat.UpgradeOpen();
            var ratr = new RegAppTableRecord { Name = RegAppName };
            rat.Add(ratr);
            tr.AddNewlyCreatedDBObject(ratr, true);
        }

        public static void Attach(DBObject obj, RebarItemSpec spec, Database db, Transaction tr)
        {
            EnsureRegApp(db, tr);
            using var rb = new ResultBuffer(
                new TypedValue((int)DxfCode.ExtendedDataRegAppName, RegAppName),
                new TypedValue((int)DxfCode.ExtendedDataAsciiString, spec.SerializeXDataPayload())
            );
            obj.XData = rb;
        }

        public static bool TryRead(DBObject obj, out RebarItemSpec? spec)
        {
            spec = null;
            using ResultBuffer? rb = obj.GetXDataForApplication(RegAppName);
            if (rb == null)
            {
                return false;
            }

            foreach (TypedValue tv in rb)
            {
                if (tv.TypeCode == (int)DxfCode.ExtendedDataAsciiString && tv.Value is string payload)
                {
                    return RebarItemSpec.TryDeserializeXDataPayload(payload, out spec);
                }
            }
            return false;
        }
    }
}
