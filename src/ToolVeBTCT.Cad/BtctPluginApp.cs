using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

[assembly: ExtensionApplication(typeof(ToolVeBTCT.Cad.BtctPluginApp))]

namespace ToolVeBTCT.Cad
{
    public sealed class BtctPluginApp : IExtensionApplication
    {
        public void Initialize()
        {
            Document? doc = AcadApp.DocumentManager.MdiActiveDocument;
            doc?.Editor.WriteMessage("\n[Tool Vẽ BTCT] Khởi tạo thành công (TCVN 5574:2018). Gõ lệnh BT_DAM hoặc BT_D (nhanh: BT_DAM_NHANH) để vẽ Dầm BTCT.");
        }

        public void Terminate()
        {
        }
    }
}
