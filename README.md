# Tool Vẽ BTCT (AutoCAD C# .NET Plugin - TCVN 5574:2018)

Plugin AutoCAD C# .NET độc lập hỗ trợ triển khai bản vẽ kết cấu Bê Tông Cốt Thép (BTCT) theo tiêu chuẩn Việt Nam **TCVN 5574:2018** (đơn vị `mm`, thép `Ø` / `CB240-T` - `CB500-V`), hỗ trợ đa phiên bản **AutoCAD 2020–2026** (`net47`, `net48`, `net8.0-windows`).

## Lộ trình các Module
- [x] **Module 1:** Lõi chung (TCVN Core, Layer/Style, XData) + Vẽ Dầm BTCT (`BT_DAM`, `BT_D`, `BT_DAM_NHANH`)
- [ ] **Module 2:** Vẽ Cột BTCT (`BT_COT`, `BT_C`)
- [ ] **Module 3:** Vẽ Thép Sàn BTCT (`BT_SAN`, `BT_S`)
- [ ] **Module 4:** Vẽ Móng BTCT (`BT_MONG`, `BT_M`)
- [ ] **Module 5:** Bảng Thống Kê Cốt Thép Tự Động (`BT_TKCT`, `BT_TK`)

## Cấu trúc thư mục
- `src/ToolVeBTCT.Core`: Lõi tính toán TCVN, danh mục thép, hệ thống Layer chuẩn BTCT, bộ sinh hình học Dầm & dữ liệu XData (`TOOL_BTCT_REBAR`).
- `src/ToolVeBTCT.Cad`: Lớp tích hợp AutoCAD (`CadStyleManager`, `RebarXDataService`, `CadDrawHelper`, `BeamForm` có Preview trực tiếp, `BeamDrawCommand`).
- `tests/ToolVeBTCT.Tests`: Bộ Unit Test xUnit kiểm tra tính toán cốt thép & hình học.
- `bundle/ToolVeBTCT.bundle`: Manifest `PackageContents.xml` để cài đặt vào `%ProgramData%\Autodesk\ApplicationPlugins\`.

## Build & Test
```bash
dotnet test tests/ToolVeBTCT.Tests/ToolVeBTCT.Tests.csproj
dotnet build src/ToolVeBTCT.Cad/ToolVeBTCT.Cad.csproj -c Release
```
