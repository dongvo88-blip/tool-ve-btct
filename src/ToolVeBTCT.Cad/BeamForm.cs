using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using ToolVeBTCT.Core;

namespace ToolVeBTCT.Cad
{
    public sealed class BeamForm : Form
    {
        private readonly TextBox _txtName = new();
        private readonly NumericUpDown _numQty = new();
        private readonly NumericUpDown _numWidth = new();
        private readonly NumericUpDown _numHeight = new();
        private readonly NumericUpDown _numCover = new();
        private readonly NumericUpDown _numSlab = new();
        private readonly ComboBox _cmbScale = new();

        private readonly NumericUpDown _numTopMainCount = new();
        private readonly ComboBox _cmbTopMainDia = new();
        private readonly NumericUpDown _numBotMainCount = new();
        private readonly ComboBox _cmbBotMainDia = new();
        private readonly NumericUpDown _numSideCount = new();
        private readonly ComboBox _cmbSideDia = new();

        private readonly DataGridView _dgvSpans = new();
        private readonly Button _btnAddSpan = new();
        private readonly Button _btnRemoveSpan = new();
        private readonly Panel _pnlPreview = new();
        private readonly Label _lblSummary = new();
        private readonly Button _btnOk = new();
        private readonly Button _btnCancel = new();

        private BeamModel _model;

        public BeamModel ResultModel => _model;

        public BeamForm(BeamModel initialModel)
        {
            _model = initialModel;
            InitializeUi();
            LoadModelToUi();
        }

        private void InitializeUi()
        {
            Text = "Tool Vẽ BTCT - Dầm BTCT (TCVN 5574:2018)";
            Size = new Size(1060, 690);
            MinimumSize = new Size(960, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F);

            var mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(10)
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
            mainSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainSplit.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            var leftPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 140));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Group 1: General
            var grpGen = new GroupBox { Text = "1. Thông số chung & Tiết diện (mm)", Dock = DockStyle.Fill };
            var tblGen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 3, Padding = new Padding(6) };
            for (int i = 0; i < 6; i++) tblGen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, i % 2 == 0 ? 15 : 18.3f));

            ConfigureNum(_numQty, 1, 500, 1);
            ConfigureNum(_numWidth, 150, 2000, 220, 10);
            ConfigureNum(_numHeight, 200, 3000, 500, 50);
            ConfigureNum(_numCover, 15, 80, 25, 5);
            ConfigureNum(_numSlab, 0, 500, 120, 10);

            _cmbScale.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbScale.Items.AddRange(new object[] { "1/10", "1/20", "1/25", "1/50", "1/100" });

            tblGen.Controls.Add(new Label { Text = "Tên dầm:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            tblGen.Controls.Add(_txtName, 1, 0); _txtName.Dock = DockStyle.Fill;
            tblGen.Controls.Add(new Label { Text = "Số lượng:", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
            tblGen.Controls.Add(_numQty, 3, 0); _numQty.Dock = DockStyle.Fill;
            tblGen.Controls.Add(new Label { Text = "Tỷ lệ:", AutoSize = true, Anchor = AnchorStyles.Left }, 4, 0);
            tblGen.Controls.Add(_cmbScale, 5, 0); _cmbScale.Dock = DockStyle.Fill;

            tblGen.Controls.Add(new Label { Text = "Rộng b:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            tblGen.Controls.Add(_numWidth, 1, 1); _numWidth.Dock = DockStyle.Fill;
            tblGen.Controls.Add(new Label { Text = "Cao h:", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 1);
            tblGen.Controls.Add(_numHeight, 3, 1); _numHeight.Dock = DockStyle.Fill;
            tblGen.Controls.Add(new Label { Text = "Bảo vệ c:", AutoSize = true, Anchor = AnchorStyles.Left }, 4, 1);
            tblGen.Controls.Add(_numCover, 5, 1); _numCover.Dock = DockStyle.Fill;

            tblGen.Controls.Add(new Label { Text = "Dày sàn:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            tblGen.Controls.Add(_numSlab, 1, 2); _numSlab.Dock = DockStyle.Fill;

            grpGen.Controls.Add(tblGen);
            leftPanel.Controls.Add(grpGen, 0, 0);

            // Group 2: Main Rebar
            var grpMain = new GroupBox { Text = "2. Cốt thép dọc chạy suốt", Dock = DockStyle.Fill };
            var tblMain = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 3, Padding = new Padding(6) };
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));

            ConfigureNum(_numTopMainCount, 2, 12, 2);
            ConfigureNum(_numBotMainCount, 2, 12, 3);
            ConfigureNum(_numSideCount, 0, 6, 0);
            FillDiameterCombo(_cmbTopMainDia);
            FillDiameterCombo(_cmbBotMainDia);
            FillDiameterCombo(_cmbSideDia);

            tblMain.Controls.Add(new Label { Text = "Thép chủ trên:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            tblMain.Controls.Add(_numTopMainCount, 1, 0); _numTopMainCount.Dock = DockStyle.Fill;
            tblMain.Controls.Add(new Label { Text = "thanh Ø", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
            tblMain.Controls.Add(_cmbTopMainDia, 3, 0); _cmbTopMainDia.Dock = DockStyle.Fill;

            tblMain.Controls.Add(new Label { Text = "Thép chủ dưới:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            tblMain.Controls.Add(_numBotMainCount, 1, 1); _numBotMainCount.Dock = DockStyle.Fill;
            tblMain.Controls.Add(new Label { Text = "thanh Ø", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 1);
            tblMain.Controls.Add(_cmbBotMainDia, 3, 1); _cmbBotMainDia.Dock = DockStyle.Fill;

            tblMain.Controls.Add(new Label { Text = "Thép giá (mỗi mặt):", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            tblMain.Controls.Add(_numSideCount, 1, 2); _numSideCount.Dock = DockStyle.Fill;
            tblMain.Controls.Add(new Label { Text = "thanh Ø", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 2);
            tblMain.Controls.Add(_cmbSideDia, 3, 2); _cmbSideDia.Dock = DockStyle.Fill;

            grpMain.Controls.Add(tblMain);
            leftPanel.Controls.Add(grpMain, 0, 1);

            // Group 3: Spans Grid
            var grpSpans = new GroupBox { Text = "3. Nhịp dầm, Thép gia cường & Thép đai", Dock = DockStyle.Fill };
            var spanLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(6) };
            spanLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            spanLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

            _dgvSpans.Dock = DockStyle.Fill;
            _dgvSpans.AllowUserToAddRows = false;
            _dgvSpans.AllowUserToDeleteRows = false;
            _dgvSpans.RowHeadersVisible = false;
            _dgvSpans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvSpans.Columns.Add("SpanNo", "Nhịp");
            _dgvSpans.Columns["SpanNo"].ReadOnly = true;
            _dgvSpans.Columns["SpanNo"].FillWeight = 45;
            _dgvSpans.Columns.Add("Length", "L (mm)");
            _dgvSpans.Columns.Add("TopLeft", "Gối T (nØd)");
            _dgvSpans.Columns.Add("TopRight", "Gối P (nØd)");
            _dgvSpans.Columns.Add("BotMid", "Bụng (nØd)");
            _dgvSpans.Columns.Add("Stirrup", "Đai (Ød-ag-an)");

            var btnSpanBar = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            _btnAddSpan.Text = "+ Thêm nhịp";
            _btnAddSpan.AutoSize = true;
            _btnAddSpan.Click += (_, _) => AddSpan();
            _btnRemoveSpan.Text = "- Xóa nhịp cuối";
            _btnRemoveSpan.AutoSize = true;
            _btnRemoveSpan.Click += (_, _) => RemoveLastSpan();
            btnSpanBar.Controls.Add(_btnAddSpan);
            btnSpanBar.Controls.Add(_btnRemoveSpan);

            spanLayout.Controls.Add(_dgvSpans, 0, 0);
            spanLayout.Controls.Add(btnSpanBar, 0, 1);
            grpSpans.Controls.Add(spanLayout);
            leftPanel.Controls.Add(grpSpans, 0, 2);

            // Right: Preview + Summary
            var grpPreview = new GroupBox { Text = "Xem trước (Mặt đứng & Mặt cắt 1-1 / 2-2)", Dock = DockStyle.Fill };
            var prevLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(6) };
            prevLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            prevLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            _pnlPreview.Dock = DockStyle.Fill;
            _pnlPreview.BackColor = Color.FromArgb(24, 28, 36);
            _pnlPreview.Paint += OnPreviewPaint;

            _lblSummary.Dock = DockStyle.Fill;
            _lblSummary.ForeColor = Color.DarkSlateGray;
            _lblSummary.TextAlign = ContentAlignment.MiddleLeft;

            prevLayout.Controls.Add(_pnlPreview, 0, 0);
            prevLayout.Controls.Add(_lblSummary, 0, 1);
            grpPreview.Controls.Add(prevLayout);

            // Bottom buttons
            var pnlBtns = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            _btnOk.Text = "Vẽ vào CAD";
            _btnOk.Width = 120;
            _btnOk.Height = 32;
            _btnOk.Click += OnOkClick;

            _btnCancel.Text = "Hủy";
            _btnCancel.Width = 90;
            _btnCancel.Height = 32;
            _btnCancel.DialogResult = DialogResult.Cancel;

            pnlBtns.Controls.Add(_btnCancel);
            pnlBtns.Controls.Add(_btnOk);

            mainSplit.Controls.Add(leftPanel, 0, 0);
            mainSplit.Controls.Add(grpPreview, 1, 0);
            mainSplit.SetColumnSpan(pnlBtns, 2);
            mainSplit.Controls.Add(pnlBtns, 0, 1);
            Controls.Add(mainSplit);

            AcceptButton = _btnOk;
            CancelButton = _btnCancel;

            // Live refresh hooks
            _txtName.TextChanged += (_, _) => RefreshPreview();
            _numQty.ValueChanged += (_, _) => RefreshPreview();
            _numWidth.ValueChanged += (_, _) => RefreshPreview();
            _numHeight.ValueChanged += (_, _) => RefreshPreview();
            _numCover.ValueChanged += (_, _) => RefreshPreview();
            _numSlab.ValueChanged += (_, _) => RefreshPreview();
            _cmbScale.SelectedIndexChanged += (_, _) => RefreshPreview();
            _numTopMainCount.ValueChanged += (_, _) => RefreshPreview();
            _cmbTopMainDia.SelectedIndexChanged += (_, _) => RefreshPreview();
            _numBotMainCount.ValueChanged += (_, _) => RefreshPreview();
            _cmbBotMainDia.SelectedIndexChanged += (_, _) => RefreshPreview();
            _numSideCount.ValueChanged += (_, _) => RefreshPreview();
            _cmbSideDia.SelectedIndexChanged += (_, _) => RefreshPreview();
            _dgvSpans.CellEndEdit += (_, _) => RefreshPreview();
        }

        private static void ConfigureNum(NumericUpDown num, int min, int max, int val, int inc = 1)
        {
            num.Minimum = min;
            num.Maximum = max;
            num.Value = Math.Max(min, Math.Min(max, val));
            num.Increment = inc;
        }

        private static void FillDiameterCombo(ComboBox cmb)
        {
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (int d in TcvnRebarCatalog.StandardDiameters)
            {
                cmb.Items.Add(d);
            }
            cmb.SelectedItem = 20;
        }

        private void LoadModelToUi()
        {
            _txtName.Text = _model.BeamName;
            _numQty.Value = Math.Max(1, _model.Quantity);
            _numWidth.Value = (decimal)_model.WidthMm;
            _numHeight.Value = (decimal)_model.HeightMm;
            _numCover.Value = (decimal)_model.CoverMm;
            _numSlab.Value = (decimal)_model.SlabThicknessMm;
            _cmbScale.SelectedItem = $"1/{_model.ScaleDenominator}";
            if (_cmbScale.SelectedIndex < 0) _cmbScale.SelectedItem = "1/25";

            _numTopMainCount.Value = _model.TopMainCount;
            _cmbTopMainDia.SelectedItem = _model.TopMainDiaMm;
            _numBotMainCount.Value = _model.BottomMainCount;
            _cmbBotMainDia.SelectedItem = _model.BottomMainDiaMm;
            _numSideCount.Value = _model.SideBarCountPerFace;
            _cmbSideDia.SelectedItem = _model.SideBarDiaMm;

            _dgvSpans.Rows.Clear();
            for (int i = 0; i < _model.Spans.Count; i++)
            {
                var sp = _model.Spans[i];
                _dgvSpans.Rows.Add(
                    $"Nhịp {i + 1}",
                    sp.SpanLengthMm.ToString("0"),
                    $"{sp.TopExtraLeftCount}Ø{sp.TopExtraLeftDiaMm}",
                    $"{sp.TopExtraRightCount}Ø{sp.TopExtraRightDiaMm}",
                    $"{sp.BottomExtraMidCount}Ø{sp.BottomExtraMidDiaMm}",
                    $"Ø{sp.StirrupDiaMm}-{sp.StirrupSpacingSupportMm}-{sp.StirrupSpacingMidMm}"
                );
            }

            RefreshPreview();
        }

        private bool TryReadUiToModel(out BeamModel model, out string error)
        {
            model = new BeamModel
            {
                BeamName = _txtName.Text.Trim(),
                Quantity = (int)_numQty.Value,
                WidthMm = (double)_numWidth.Value,
                HeightMm = (double)_numHeight.Value,
                CoverMm = (double)_numCover.Value,
                SlabThicknessMm = (double)_numSlab.Value,
                ScaleDenominator = ParseScale(_cmbScale.SelectedItem?.ToString()),
                TopMainCount = (int)_numTopMainCount.Value,
                TopMainDiaMm = (int)(_cmbTopMainDia.SelectedItem ?? 20),
                BottomMainCount = (int)_numBotMainCount.Value,
                BottomMainDiaMm = (int)(_cmbBotMainDia.SelectedItem ?? 20),
                SideBarCountPerFace = (int)_numSideCount.Value,
                SideBarDiaMm = (int)(_cmbSideDia.SelectedItem ?? 12),
                Supports = new List<BeamSupportInput>(),
                Spans = new List<BeamSpanInput>()
            };

            for (int i = 0; i <= _dgvSpans.Rows.Count; i++)
            {
                model.Supports.Add(new BeamSupportInput
                {
                    AxisName = (i + 1).ToString(),
                    ColumnWidthMm = i < _model.Supports.Count ? _model.Supports[i].ColumnWidthMm : 300
                });
            }

            for (int i = 0; i < _dgvSpans.Rows.Count; i++)
            {
                var row = _dgvSpans.Rows[i];
                if (!double.TryParse(row.Cells["Length"].Value?.ToString(), out double len))
                {
                    error = $"Chiều dài nhịp {i + 1} không hợp lệ.";
                    return false;
                }

                ParseBarText(row.Cells["TopLeft"].Value?.ToString(), out int tlC, out int tlD);
                ParseBarText(row.Cells["TopRight"].Value?.ToString(), out int trC, out int trD);
                ParseBarText(row.Cells["BotMid"].Value?.ToString(), out int bmC, out int bmD);
                ParseStirrupText(row.Cells["Stirrup"].Value?.ToString(), out int sd, out int ag, out int an);

                model.Spans.Add(new BeamSpanInput
                {
                    SpanLengthMm = len,
                    TopExtraLeftCount = tlC,
                    TopExtraLeftDiaMm = tlD,
                    TopExtraRightCount = trC,
                    TopExtraRightDiaMm = trD,
                    BottomExtraMidCount = bmC,
                    BottomExtraMidDiaMm = bmD,
                    StirrupDiaMm = sd,
                    StirrupSpacingSupportMm = ag,
                    StirrupSpacingMidMm = an,
                    StirrupLegs = 2
                });
            }

            return model.Validate(out error);
        }

        private static int ParseScale(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 25;
            string[] parts = text.Split('/');
            return parts.Length == 2 && int.TryParse(parts[1], out int s) ? s : 25;
        }

        private static void ParseBarText(string? txt, out int count, out int dia)
        {
            count = 0;
            dia = 18;
            if (string.IsNullOrWhiteSpace(txt)) return;
            string clean = txt.Trim().ToUpperInvariant().Replace("D", "Ø").Replace("FI", "Ø");
            string[] parts = clean.Split('Ø');
            if (parts.Length == 2 && int.TryParse(parts[0], out int c) && int.TryParse(parts[1], out int d))
            {
                count = c;
                dia = d;
            }
        }

        private static void ParseStirrupText(string? txt, out int dia, out int aSupport, out int aMid)
        {
            dia = 8;
            aSupport = 150;
            aMid = 200;
            if (string.IsNullOrWhiteSpace(txt)) return;
            string clean = txt.Trim().ToUpperInvariant().Replace("Ø", "").Replace("D", "");
            string[] parts = clean.Split('-');
            if (parts.Length >= 1 && int.TryParse(parts[0], out int d)) dia = d;
            if (parts.Length >= 2 && int.TryParse(parts[1], out int ag)) aSupport = ag;
            if (parts.Length >= 3 && int.TryParse(parts[2], out int an)) aMid = an;
        }

        private void AddSpan()
        {
            int idx = _dgvSpans.Rows.Count + 1;
            _dgvSpans.Rows.Add($"Nhịp {idx}", "4500", "2Ø18", "2Ø18", "1Ø18", "Ø8-150-200");
            RefreshPreview();
        }

        private void RemoveLastSpan()
        {
            if (_dgvSpans.Rows.Count > 1)
            {
                _dgvSpans.Rows.RemoveAt(_dgvSpans.Rows.Count - 1);
                RefreshPreview();
            }
        }

        private void RefreshPreview()
        {
            if (TryReadUiToModel(out var m, out _))
            {
                _model = m;
                var plan = BeamGeometryEngine.Build(m, new Pt2(0, 0));
                double totalKg = plan.RebarItems.Sum(r => TcvnRebarCatalog.GetTotalWeightKg(r.DiameterMm, r.TotalLengthMm, r.Quantity));
                _lblSummary.Text = $"Tổng số hiệu thép: {plan.RebarItems.Count} | Khối lượng ước tính: {totalKg:0.0} kg";
            }
            _pnlPreview.Invalidate();
        }

        private void OnPreviewPaint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (!TryReadUiToModel(out var m, out string err))
            {
                using var br = new SolidBrush(Color.OrangeRed);
                g.DrawString(err, Font, br, 12, 12);
                return;
            }

            var plan = BeamGeometryEngine.Build(m, new Pt2(0, 0));
            double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
            void Expand(Pt2 p)
            {
                if (p.X < minX) minX = p.X;
                if (p.Y < minY) minY = p.Y;
                if (p.X > maxX) maxX = p.X;
                if (p.Y > maxY) maxY = p.Y;
            }

            foreach (var l in plan.Lines) { Expand(l.Start); Expand(l.End); }
            foreach (var pl in plan.Polylines) foreach (var p in pl.Points) Expand(p);
            foreach (var c in plan.Circles) { Expand(c.Center.Offset(-c.Radius, -c.Radius)); Expand(c.Center.Offset(c.Radius, c.Radius)); }

            double w = Math.Max(1, maxX - minX);
            double h = Math.Max(1, maxY - minY);
            float pad = 20f;
            float sx = (float)((_pnlPreview.Width - 2 * pad) / w);
            float sy = (float)((_pnlPreview.Height - 2 * pad) / h);
            float s = Math.Min(sx, sy);

            float ToPxX(double x) => pad + (float)((x - minX) * s);
            float ToPxY(double y) => _pnlPreview.Height - pad - (float)((y - minY) * s);

            Color GetColor(string layer) => layer switch
            {
                LayerStandards.MainRebar => Color.FromArgb(255, 90, 90),
                LayerStandards.StirrupRebar => Color.FromArgb(80, 220, 120),
                LayerStandards.AxisLine => Color.FromArgb(130, 130, 150),
                LayerStandards.SupportOutline => Color.FromArgb(140, 140, 140),
                _ => Color.WhiteSmoke
            };

            foreach (var l in plan.Lines)
            {
                using var pen = new Pen(GetColor(l.Layer), 1f);
                g.DrawLine(pen, ToPxX(l.Start.X), ToPxY(l.Start.Y), ToPxX(l.End.X), ToPxY(l.End.Y));
            }
            foreach (var pl in plan.Polylines)
            {
                if (pl.Points.Count < 2) continue;
                float pw = pl.Layer == LayerStandards.MainRebar ? 2f : 1.2f;
                using var pen = new Pen(GetColor(pl.Layer), pw);
                var pts = pl.Points.Select(p => new PointF(ToPxX(p.X), ToPxY(p.Y))).ToArray();
                if (pl.Closed) g.DrawPolygon(pen, pts); else g.DrawLines(pen, pts);
            }
            foreach (var c in plan.Circles)
            {
                float r = Math.Max(2f, (float)(c.Radius * s));
                float cx = ToPxX(c.Center.X) - r;
                float cy = ToPxY(c.Center.Y) - r;
                if (c.Filled)
                {
                    using var br = new SolidBrush(GetColor(c.Layer));
                    g.FillEllipse(br, cx, cy, r * 2, r * 2);
                }
                else
                {
                    using var pen = new Pen(GetColor(c.Layer), 1f);
                    g.DrawEllipse(pen, cx, cy, r * 2, r * 2);
                }
            }
        }

        private void OnOkClick(object? sender, EventArgs e)
        {
            if (!TryReadUiToModel(out var m, out string err))
            {
                MessageBox.Show(err, "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _model = m;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
