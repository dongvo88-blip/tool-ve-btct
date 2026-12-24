using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using System.Linq;
using System.Windows.Forms;
using ToolVeBTCT.Core;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

[assembly: CommandClass(typeof(ToolVeBTCT.Cad.BeamDrawCommand))]

namespace ToolVeBTCT.Cad
{
    public sealed class BeamDrawCommand
    {
        private static BeamModel _lastModel = BeamModel.CreateDefault2Span();

        [CommandMethod("BT_DAM")]
        [CommandMethod("BT_D")]
        public void DrawBeamWithDialog()
        {
            Document? doc = AcadApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            Editor ed = doc.Editor;

            using var form = new BeamForm(_lastModel);
            if (AcadApp.ShowModalDialog(form) != DialogResult.OK)
            {
                ed.WriteMessage("\nĐã hủy lệnh vẽ dầm.");
                return;
            }

            _lastModel = form.ResultModel;
            ExecuteDraw(doc, _lastModel);
        }

        [CommandMethod("BT_DAM_NHANH")]
        public void DrawBeamQuick()
        {
            Document? doc = AcadApp.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            ExecuteDraw(doc, _lastModel);
        }

        private static void ExecuteDraw(Document doc, BeamModel model)
        {
            Editor ed = doc.Editor;
            PromptPointResult ppr = ed.GetPoint("\nChọn điểm đặt dầm (góc dưới trục 1): ");
            if (ppr.Status != PromptStatus.OK)
            {
                return;
            }

            var origin = new Pt2(ppr.Value.X, ppr.Value.Y);
            BeamDrawingPlan plan = BeamGeometryEngine.Build(model, origin);

            Database db = doc.Database;
            using (doc.LockDocument())
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                CadDrawHelper.DrawPlan(db, tr, btr, plan, model.ScaleDenominator);
                tr.Commit();
            }

            double totalKg = plan.RebarItems.Sum(r => TcvnRebarCatalog.GetTotalWeightKg(r.DiameterMm, r.TotalLengthMm, r.Quantity));
            ed.WriteMessage($"\n[Tool Vẽ BTCT] Đã vẽ dầm {model.BeamName} ({model.WidthMm:0}x{model.HeightMm:0}, {model.Spans.Count} nhịp) - {plan.RebarItems.Count} số hiệu thép, tổng khối lượng ~ {totalKg:0.0} kg.");
        }
    }
}
