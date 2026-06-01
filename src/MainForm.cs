namespace CSVSplitter;

public class MainForm : Form
{
    // State
    private string[]? _headers;
    private List<Dictionary<string, string>>? _rows;
    private string? _dateHeader;
    private bool _verified;
    private DateTime _minDate, _maxDate;
    private string _periodType = "Semanal";

    // Controls - CSV
    private TextBox txtCsv = null!;
    private Button btnCsv = null!;

    // Controls - Header
    private GroupBox grpHeader = null!;
    private Label lblInit = null!;
    private ComboBox comboHeader = null!;
    private Button btnValidar = null!;
    private ProgressBar progressInit = null!;

    // Controls - Range
    private GroupBox grpRango = null!;
    private RadioButton rbYear = null!, rbYearMonth = null!, rbCustom = null!;
    private Label lblDet = null!;
    private ComboBox comboAnio = null!, comboMes = null!;
    private Label lblMes = null!;
    private DateTimePicker dtInicio = null!, dtFin = null!;
    private Label lblIni = null!, lblFin = null!;

    // Controls - Mode
    private GroupBox grpModo = null!;
    private RadioButton rbModoUnico = null!, rbModoPeriodo = null!;

    // Controls - Period
    private GroupBox grpPeriodo = null!;
    private RadioButton rbDia = null!, rbSem = null!, rbQnc = null!, rbMen = null!;
    private RadioButton rbTri = null!, rbSemes = null!, rbAnu = null!;
    private CheckBox chkDividirSemana = null!;

    // Controls - Output
    private TextBox txtDestino = null!, txtSuffix = null!;
    private Button btnDestino = null!, btnIniciar = null!;
    private CheckBox chkCrearCarpeta = null!;

    // Controls - Progress
    private ProgressBar progressMain = null!;
    private Label lblEstado = null!;

    public MainForm()
    {
        Text = "Exportar registros por períodos (CSV) v2";
        ClientSize = new Size(900, 720);
        StartPosition = FormStartPosition.CenterScreen;
        string iconPath = Path.Combine(AppContext.BaseDirectory, "icon.ico");
        if (File.Exists(iconPath))
            this.Icon = new Icon(iconPath);
        AutoScaleMode = AutoScaleMode.Dpi;
        BuildUI();
        WireEvents();
        UpdateModeUI();
        UpdateRangeUI();
        UpdateStartButton();
    }

    private void BuildUI()
    {
        int y = 8;

        // Intro
        var lblIntro = new Label
        {
            Location = new Point(12, y), MaximumSize = new Size(860, 0), AutoSize = true,
            Text = "1) Seleccione el CSV. 2) Elija el header y presione Validar. 3) Defina el rango. 4) Salida."
        };
        Controls.Add(lblIntro); y += 24;

        // 1) CSV
        var grpCsv = new GroupBox { Text = "1) Archivo CSV", Location = new Point(12, y), Size = new Size(876, 56), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        txtCsv = new TextBox { Location = new Point(12, 22), Size = new Size(760, 24), ReadOnly = true, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        btnCsv = new Button { Location = new Point(780, 20), Size = new Size(70, 26), Text = "…", Anchor = AnchorStyles.Top | AnchorStyles.Right };
        grpCsv.Controls.AddRange(new Control[] { txtCsv, btnCsv });
        Controls.Add(grpCsv); y += 64;

        // 2) Header
        grpHeader = new GroupBox { Text = "2) Campo de fecha (se verifica todo el CSV)", Location = new Point(12, y), Size = new Size(876, 110), Enabled = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        lblInit = new Label { Location = new Point(12, 18), Size = new Size(850, 16), Text = "Seleccione el header y presione Validar." };
        var lblHeader = new Label { Location = new Point(12, 44), Size = new Size(55, 20), Text = "Header:" };
        comboHeader = new ComboBox { Location = new Point(70, 42), Size = new Size(270, 24), DropDownStyle = ComboBoxStyle.DropDownList };
        btnValidar = new Button { Location = new Point(346, 41), Size = new Size(90, 26), Text = "Validar", Enabled = false };
        progressInit = new ProgressBar { Location = new Point(12, 74), Size = new Size(850, 18), Style = ProgressBarStyle.Continuous, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        grpHeader.Controls.AddRange(new Control[] { lblInit, lblHeader, comboHeader, btnValidar, progressInit });
        Controls.Add(grpHeader); y += 118;

        // 3) Range
        grpRango = new GroupBox { Text = "3) Rango de fechas (limitado por el CSV verificado)", Location = new Point(12, y), Size = new Size(876, 140), Enabled = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        int yRad = 24;
        rbYear = new RadioButton { Text = "Por año", Location = new Point(12, yRad), AutoSize = true, Checked = true };
        rbYearMonth = new RadioButton { Text = "Por año y mes", Location = new Point(110, yRad), AutoSize = true };
        rbCustom = new RadioButton { Text = "Rango personalizado", Location = new Point(230, yRad), AutoSize = true };
        lblDet = new Label { Location = new Point(12, yRad + 22), Size = new Size(850, 18), Text = "Rango detectado: –" };
        int yCtl = yRad + 50;
        var lblAnio = new Label { Location = new Point(12, yCtl), Size = new Size(28, 18), Text = "Año:" };
        comboAnio = new ComboBox { Location = new Point(42, yCtl - 2), Size = new Size(70, 24), DropDownStyle = ComboBoxStyle.DropDownList };
        lblMes = new Label { Location = new Point(118, yCtl), Size = new Size(28, 18), Text = "Mes:" };
        comboMes = new ComboBox { Location = new Point(150, yCtl - 2), Size = new Size(110, 24), DropDownStyle = ComboBoxStyle.DropDownList };
        lblIni = new Label { Location = new Point(270, yCtl), Size = new Size(70, 18), Text = "Fecha inicio:" };
        dtInicio = new DateTimePicker { Location = new Point(338, yCtl - 2), Format = DateTimePickerFormat.Short, Width = 120 };
        lblFin = new Label { Location = new Point(466, yCtl), Size = new Size(60, 18), Text = "Fecha fin:" };
        dtFin = new DateTimePicker { Location = new Point(526, yCtl - 2), Format = DateTimePickerFormat.Short, Width = 120 };
        grpRango.Controls.AddRange(new Control[] { rbYear, rbYearMonth, rbCustom, lblDet, lblAnio, comboAnio, lblMes, comboMes, lblIni, dtInicio, lblFin, dtFin });
        Controls.Add(grpRango); y += 152;

        // 4) Mode
        grpModo = new GroupBox { Text = "4) Modo de salida", Location = new Point(12, y), Size = new Size(876, 64), Enabled = false };
        rbModoUnico = new RadioButton { Text = "Archivo único", Location = new Point(12, 26), AutoSize = true };
        rbModoPeriodo = new RadioButton { Text = "Archivo por período", Location = new Point(130, 26), AutoSize = true, Checked = true };
        grpModo.Controls.AddRange(new Control[] { rbModoUnico, rbModoPeriodo });
        Controls.Add(grpModo); y += 72;

        // 5) Period
        grpPeriodo = new GroupBox { Text = "Período de exportación", Location = new Point(12, y), Size = new Size(876, 90), Enabled = false };
        rbDia = MkPeriodBtn("Diario", 12, 20);
        rbSem = MkPeriodBtn("Semanal", 148, 20); rbSem.Checked = true;
        rbQnc = MkPeriodBtn("Quincenal", 284, 20);
        rbMen = MkPeriodBtn("Mensual", 420, 20);
        rbTri = MkPeriodBtn("Trimestral", 12, 52);
        rbSemes = MkPeriodBtn("Semestral", 148, 52);
        rbAnu = MkPeriodBtn("Anual", 284, 52);
        chkDividirSemana = new CheckBox { Location = new Point(425, 54), Size = new Size(300, 20), Text = "Ajustar semanas exactas al rango (corta inicio/fin)", Checked = false };
        grpPeriodo.Controls.Add(chkDividirSemana);
        Controls.Add(grpPeriodo); y += 100;

        // 6) Output
        var grpOut = new GroupBox { Text = "Destino y ejecución", Location = new Point(12, y), Size = new Size(876, 112) };
        var lblDestino = new Label { Location = new Point(12, 28), Size = new Size(100, 18), Text = "Carpeta destino:" };
        txtDestino = new TextBox { Location = new Point(110, 24), Size = new Size(660, 24), ReadOnly = true };
        btnDestino = new Button { Location = new Point(780, 23), Size = new Size(70, 26), Text = "…" };
        var lblSuffix = new Label { Location = new Point(12, 70), Size = new Size(195, 18), Text = "Nombre personalizado (opcional):" };
        txtSuffix = new TextBox { Location = new Point(210, 66), Size = new Size(200, 24) };
        chkCrearCarpeta = new CheckBox { Location = new Point(430, 68), Size = new Size(150, 20), Text = "Crear subcarpeta" };
        btnIniciar = new Button { Location = new Point(600, 64), Size = new Size(170, 28), Text = "Iniciar exportación", Enabled = false };
        grpOut.Controls.AddRange(new Control[] { lblDestino, txtDestino, btnDestino, lblSuffix, txtSuffix, chkCrearCarpeta, btnIniciar });
        Controls.Add(grpOut); y += 128;

        // 7) Progress
        progressMain = new ProgressBar { Location = new Point(12, y), Size = new Size(876, 16), Style = ProgressBarStyle.Continuous };
        lblEstado = new Label { Location = new Point(12, y + 18), Size = new Size(876, 18), Text = "Listo." };
        Controls.AddRange(new Control[] { progressMain, lblEstado });
    }

    private RadioButton MkPeriodBtn(string text, int x, int y)
    {
        var rb = new RadioButton { Appearance = Appearance.Button, Size = new Size(130, 26), Location = new Point(x, y), Text = text, Tag = text };
        grpPeriodo.Controls.Add(rb);
        return rb;
    }

    private void WireEvents()
    {
        btnCsv.Click += BtnCsv_Click;
        comboHeader.SelectedIndexChanged += (_, _) => btnValidar.Enabled = comboHeader.SelectedIndex >= 0;
        btnValidar.Click += (_, _) => ValidateSelectedHeader();
        btnDestino.Click += BtnDestino_Click;
        txtSuffix.TextChanged += (_, _) => UpdateStartButton();
        btnIniciar.Click += BtnIniciar_Click;

        rbYear.CheckedChanged += (_, _) => { UpdateRangeUI(); UpdateStartButton(); };
        rbYearMonth.CheckedChanged += (_, _) => { UpdateRangeUI(); UpdateStartButton(); };
        rbCustom.CheckedChanged += (_, _) => { UpdateRangeUI(); UpdateStartButton(); };
        dtInicio.ValueChanged += (_, _) => UpdateStartButton();
        dtFin.ValueChanged += (_, _) => UpdateStartButton();

        rbModoUnico.CheckedChanged += (_, _) => { UpdateModeUI(); UpdateStartButton(); };
        rbModoPeriodo.CheckedChanged += (_, _) => { UpdateModeUI(); UpdateStartButton(); };

        rbDia.Click += (_, _) => { _periodType = "Diario"; chkDividirSemana.Enabled = false; };
        rbSem.Click += (_, _) => { _periodType = "Semanal"; chkDividirSemana.Enabled = true; };
        rbQnc.Click += (_, _) => { _periodType = "Quincenal"; chkDividirSemana.Enabled = false; };
        rbMen.Click += (_, _) => { _periodType = "Mensual"; chkDividirSemana.Enabled = false; };
        rbTri.Click += (_, _) => { _periodType = "Trimestral"; chkDividirSemana.Enabled = false; };
        rbSemes.Click += (_, _) => { _periodType = "Semestral"; chkDividirSemana.Enabled = false; };
        rbAnu.Click += (_, _) => { _periodType = "Anual"; chkDividirSemana.Enabled = false; };
    }

    private void BtnCsv_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog { Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*" };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        txtCsv.Text = ofd.FileName;
        comboHeader.Items.Clear();
        grpHeader.Enabled = true;
        lblInit.Text = "Leyendo CSV...";
        progressInit.Value = 0;
        _rows = null; _headers = null; _verified = false;
        grpRango.Enabled = false; grpModo.Enabled = false; grpPeriodo.Enabled = false;
        btnValidar.Enabled = false;
        UpdateRangeUI(); UpdateStartButton();

        try
        {
            var (headers, rows) = CsvHelpers.ReadCsv(txtCsv.Text);
            _headers = headers;
            _rows = rows;

            if (_rows.Count == 0)
            {
                MessageBox.Show("El CSV está vacío.", "CSV vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                grpHeader.Enabled = false;
                return;
            }

            foreach (var h in _headers)
                comboHeader.Items.Add(h.TrimStart('\uFEFF').Trim());

            comboHeader.Enabled = true;
            btnValidar.Enabled = comboHeader.Items.Count > 0;
            lblInit.Text = "Seleccione el header y presione Validar.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo leer el CSV.\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            grpHeader.Enabled = false;
        }
    }

    private void ValidateSelectedHeader()
    {
        if (_rows == null || _headers == null) return;
        var sel = comboHeader.SelectedItem?.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(sel)) return;

        // Find actual header name
        _dateHeader = null;
        foreach (var h in _headers)
        {
            if (h.TrimStart('\uFEFF').Trim().Equals(sel, StringComparison.OrdinalIgnoreCase))
            { _dateHeader = h; break; }
        }
        if (_dateHeader == null)
        {
            MessageBox.Show("No se encontró el header seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        lblInit.Text = "Verificando fechas (0%)…";
        progressInit.Value = 0;
        var min = DateTime.MaxValue;
        var max = DateTime.MinValue;
        int bad = 0;
        var examples = new List<string>();
        int cnt = _rows.Count;
        int upd = Math.Max(1, cnt / 200);

        for (int i = 0; i < cnt; i++)
        {
            var s = _rows[i].GetValueOrDefault(_dateHeader, "").Trim();
            var dt = CsvHelpers.ParseDateStrict(s);
            if (dt.HasValue)
            {
                if (dt.Value < min) min = dt.Value;
                if (dt.Value > max) max = dt.Value;
            }
            else
            {
                bad++;
                if (examples.Count < 5 && s != "") examples.Add(s);
            }

            if ((i + 1) % upd == 0 || i + 1 == cnt)
            {
                int pct = (int)((i + 1.0) / cnt * 100);
                progressInit.Value = Math.Min(pct, 100);
                lblInit.Text = $"Verificando fechas {i + 1}/{cnt}…";
                Application.DoEvents();
            }
        }

        if (bad > 0)
        {
            var list = string.Join(", ", CsvHelpers.SupportedFormats);
            var sample = examples.Count > 0 ? $"\nEjemplos inválidos: {string.Join(", ", examples)}" : "";
            MessageBox.Show($"Hay {bad} filas con formato de fecha no compatible en '{sel}'.{sample}\n\nFormatos permitidos:\n{list}",
                "Formato de fecha incompatible", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _verified = false;
            lblInit.Text = "Formato incompatible. Corrija el CSV o elija otra columna.";
            grpRango.Enabled = false; grpModo.Enabled = false; grpPeriodo.Enabled = false;
            UpdateRangeUI(); UpdateStartButton();
            return;
        }

        _verified = true;
        _minDate = min.Date;
        _maxDate = max.Date;
        lblInit.Text = "Verificación OK (100%).";
        lblDet.Text = $"Rango detectado: {_minDate:dd/MM/yyyy} — {_maxDate:dd/MM/yyyy}  (registros: {cnt})";

        grpRango.Enabled = true;
        grpModo.Enabled = true;
        grpPeriodo.Enabled = rbModoPeriodo.Checked;

        dtInicio.MinDate = _minDate; dtInicio.MaxDate = _maxDate;
        dtFin.MinDate = _minDate; dtFin.MaxDate = _maxDate;
        dtInicio.Value = _minDate; dtFin.Value = _maxDate;

        PopulateYearsAndMonths();
        UpdateRangeUI();
        UpdateStartButton();
    }

    private void PopulateYearsAndMonths()
    {
        comboAnio.Items.Clear();
        for (int y = _minDate.Year; y <= _maxDate.Year; y++)
            comboAnio.Items.Add(y);
        comboAnio.SelectedItem = _minDate.Year;

        var meses = new[] { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };
        comboMes.Items.Clear();
        comboMes.Items.AddRange(meses);
        comboMes.SelectedIndex = _minDate.Month - 1;

        comboAnio.SelectedIndexChanged += (_, _) =>
        {
            if (!rbYearMonth.Checked) return;
            comboMes.Items.Clear();
            var yr = (int)comboAnio.SelectedItem!;
            int minM = yr == _minDate.Year ? _minDate.Month : 1;
            int maxM = yr == _maxDate.Year ? _maxDate.Month : 12;
            for (int m = minM; m <= maxM; m++)
                comboMes.Items.Add(meses[m - 1]);
            if (comboMes.Items.Count > 0) comboMes.SelectedIndex = 0;
        };
    }

    private void BtnDestino_Click(object? sender, EventArgs e)
    {
        using var fbd = new FolderBrowserDialog();
        if (!string.IsNullOrEmpty(txtDestino.Text) && Directory.Exists(txtDestino.Text))
            fbd.SelectedPath = txtDestino.Text;
        if (fbd.ShowDialog() == DialogResult.OK)
            txtDestino.Text = fbd.SelectedPath;
        UpdateStartButton();
    }

    private void UpdateRangeUI()
    {
        comboAnio.Enabled = grpRango.Enabled && (rbYear.Checked || rbYearMonth.Checked);
        comboMes.Enabled = grpRango.Enabled && rbYearMonth.Checked;
        lblMes.Enabled = grpRango.Enabled && rbYearMonth.Checked;
        dtInicio.Enabled = grpRango.Enabled && rbCustom.Checked;
        dtFin.Enabled = grpRango.Enabled && rbCustom.Checked;
        lblIni.Enabled = grpRango.Enabled && rbCustom.Checked;
        lblFin.Enabled = grpRango.Enabled && rbCustom.Checked;
    }

    private void UpdateModeUI()
    {
        grpPeriodo.Enabled = rbModoPeriodo.Checked && grpModo.Enabled;
        grpPeriodo.Visible = rbModoPeriodo.Checked;
        chkDividirSemana.Enabled = rbSem.Checked && grpPeriodo.Enabled;
    }

    private bool InputsValid()
    {
        if (!_verified) return false;
        if (string.IsNullOrWhiteSpace(txtDestino.Text)) return false;
        if (!Directory.Exists(txtDestino.Text)) return false;
        if (rbCustom.Checked && dtInicio.Value.Date > dtFin.Value.Date) return false;
        return true;
    }

    private void UpdateStartButton() => btnIniciar.Enabled = InputsValid();

    private void SetProgress(int done, int total, string text)
    {
        int pct = total > 0 ? (int)((double)done / total * 100) : 0;
        progressMain.Value = Math.Clamp(pct, 0, 100);
        lblEstado.Text = text;
        Application.DoEvents();
    }

    private void BtnIniciar_Click(object? sender, EventArgs e)
    {
        if (!_verified || string.IsNullOrWhiteSpace(txtDestino.Text)) return;

        var mode = rbYear.Checked ? "Year" : rbYearMonth.Checked ? "YearMonth" : "Custom";
        var yr = comboAnio.SelectedItem != null ? (int)comboAnio.SelectedItem : _minDate.Year;
        var mo = comboMes.SelectedIndex >= 0 ? comboMes.SelectedIndex + 1 : _minDate.Month;
        var single = rbModoUnico.Checked;

        // Disable controls
        var controls = new Control[] { btnIniciar, btnCsv, btnDestino, comboAnio, comboMes, dtInicio, dtFin,
            rbYear, rbYearMonth, rbCustom, rbModoPeriodo, rbModoUnico,
            rbDia, rbSem, rbQnc, rbMen, rbTri, rbSemes, rbAnu, comboHeader, txtSuffix, btnValidar,
            chkCrearCarpeta, chkDividirSemana };
        foreach (var c in controls) c.Enabled = false;
        SetProgress(0, 1, "Iniciando…");

        try
        {
            ExportPeriods(mode, yr, mo, single);
        }
        catch (Exception ex)
        {
            SetProgress(0, 1, $"Error: {ex.Message}");
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        foreach (var c in controls) c.Enabled = true;
        UpdateModeUI();
        UpdateRangeUI();
        UpdateStartButton();
    }

    private void ExportPeriods(string mode, int year, int month, bool singleFile)
    {
        var (rangeStart, rangeEnd) = CsvHelpers.GetRange(mode, year, month, dtInicio.Value, dtFin.Value);
        progressMain.Value = 0;
        int done = 0;
        SetProgress(done, 1, $"Preparando ({rangeStart:yyyy-MM-dd} - {rangeEnd:yyyy-MM-dd})");

        if (_rows == null || _dateHeader == null) throw new Exception("No hay filas cargadas.");
        int rowsCount = _rows.Count;
        done++;

        List<Segment> segments;
        if (singleFile)
        {
            segments = new List<Segment> { new(1, rangeStart, rangeEnd,
                $"Único - {rangeStart:dd-MM-yyyy} - {rangeEnd:dd-MM-yyyy}", "Único") };
        }
        else
        {
            segments = CsvHelpers.BuildSegments(_periodType, rangeStart, rangeEnd, chkDividirSemana.Checked);
        }

        if (segments.Count < 1) throw new Exception("No hay segmentos para el rango elegido.");
        int total = 1 + rowsCount + segments.Count + 1;

        lblEstado.Text = "Parseando fechas...";
        var parsed = new List<(Dictionary<string, string> Row, DateTime DateOnly)>();
        int upd = Math.Max(1, rowsCount / 200);
        for (int i = 0; i < rowsCount; i++)
        {
            var val = _rows[i].GetValueOrDefault(_dateHeader, "");
            var dt = CsvHelpers.ParseDateStrict(val);
            if (dt.HasValue) parsed.Add((_rows[i], dt.Value.Date));
            done++;
            if ((i + 1) % upd == 0 || i + 1 == rowsCount)
                SetProgress(done, total, $"Parseando fechas: {i + 1}/{rowsCount}");
        }
        if (parsed.Count == 0) throw new Exception("No se pudieron interpretar fechas en la columna seleccionada.");

        string dest;
        if (chkCrearCarpeta.Checked)
        {
            var folderTag = singleFile ? "Unico" : _periodType;
            dest = Path.Combine(txtDestino.Text, $"{folderTag}_{DateTime.Now:yyyyMMdd_HHmmss}");
            Directory.CreateDirectory(dest);
        }
        else dest = txtDestino.Text;

        var suffix = CsvHelpers.SanitizeFilePart(txtSuffix.Text);

        int k = 0;
        foreach (var seg in segments)
        {
            var filtered = parsed.Where(p => p.DateOnly >= seg.Start && p.DateOnly <= seg.End)
                                 .Select(p => p.Row).ToList();

            if (singleFile && filtered.Count == 0)
                throw new Exception("No hay registros dentro del rango seleccionado.");

            var baseName = seg.FileLabel;
            var fname = !string.IsNullOrEmpty(suffix) ? $"{baseName} - {suffix}.csv" : $"{baseName}.csv";

            if (filtered.Count > 0)
                CsvHelpers.WriteCsv(Path.Combine(dest, fname), _headers!, filtered);

            k++;
            var label = singleFile ? "Único" : _periodType;
            SetProgress(done, total, $"{label} {k}/{segments.Count}: {filtered.Count} registros -> {fname}");
            done++;
        }

        done++;
        SetProgress(done, total, $"Completado. Archivos en: {dest}");
        MessageBox.Show($"✅ Exportación finalizada.\nArchivos guardados en:\n{dest}", "Éxito",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
