using System.Diagnostics;
using System.Drawing;
using System.Text.Json;

namespace MW4Trainer;

public sealed class MainForm : Form
{
    private readonly Label _connection = new();
    private readonly Label _catalogStatus = new();
    private readonly System.Windows.Forms.Timer _poll = new() { Interval = 1500 };
    private readonly TextBox _search = new();
    private readonly ComboBox _category = new();
    private readonly ListBox _weapons = new();
    private readonly CheckedListBox _attachments = new();
    private readonly TextBox _loadoutName = new();
    private readonly Label _weaponInfo = new();
    private List<WeaponEntry> _catalog = [];
    private readonly string[] _attachmentTypes =
    [
        "Optic", "Muzzle", "Barrel", "Underbarrel", "Magazine", "Rear Grip",
        "Stock", "Laser", "Ammunition", "Bolt", "Guard", "Comb",
        "Trigger Action", "Fire Mods", "Cylinder"
    ];

    private static readonly (string Group, string[] Features)[] Sections =
    [
        ("PLAYER", ["God mode", "Infinite stamina", "Speed multiplier", "High jump", "Invisible"]),
        ("WEAPON", ["Infinite ammo", "No reload", "No recoil", "Fire-rate multiplier"]),
        ("EQUIPMENT", ["Infinite grenades", "Infinite equipment", "Instant equipment recharge"]),
        ("AI", ["Freeze enemies", "Disable enemy detection", "Passive AI"]),
        ("WORLD", ["Pause game time", "Slow motion", "Time multiplier"]),
        ("EXTRAS", ["Free camera", "FOV override", "Save current profile"])
    ];

    public MainForm()
    {
        Text = "MW4 // SINGLE PLAYER TRAINER";
        MinimumSize = new Size(900, 760);
        Size = new Size(1040, 900);
        BackColor = Color.FromArgb(15, 18, 22);
        ForeColor = Color.Gainsboro;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;

        var header = new Panel { Dock = DockStyle.Top, Height = 105, BackColor = Color.FromArgb(23, 29, 35), Padding = new Padding(22, 16, 22, 10) };
        var title = new Label { Text = "MODERN WARFARE 4", Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.FromArgb(235, 240, 244), AutoSize = true, Location = new Point(20, 12) };
        var subtitle = new Label { Text = "SINGLE PLAYER TRAINER  /  DEVELOPMENT BUILD", ForeColor = Color.FromArgb(125, 150, 160), AutoSize = true, Location = new Point(23, 51) };
        _connection.Text = "●  GAME NOT DETECTED";
        _connection.ForeColor = Color.SandyBrown;
        _connection.AutoSize = true;
        _connection.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _connection.Location = new Point(790, 27);
        header.Controls.AddRange([title, subtitle, _connection]);
        Controls.Add(header);

        var notice = new Label
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(18, 8, 18, 6),
            Text = "BUILD MISMATCH: this executable is not the Campaign Toolkit's supported Steam build. Arsenal is a preset editor; no game memory is modified.",
            ForeColor = Color.FromArgb(235, 190, 110),
            BackColor = Color.FromArgb(43, 35, 24),
            TextAlign = ContentAlignment.MiddleLeft
        };
        Controls.Add(notice);

        var scroll = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(16),
            BackColor = BackColor
        };
        Controls.Add(scroll);

        scroll.Controls.Add(BuildArsenalPanel());
        foreach (var section in Sections)
            scroll.Controls.Add(BuildFeaturePanel(section.Group, section.Features));

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Color.FromArgb(23, 29, 35) };
        footer.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = "F1  Help     |     F5  Re-scan game     |     Offline campaign only",
            ForeColor = Color.FromArgb(140, 155, 165),
            TextAlign = ContentAlignment.MiddleCenter
        });
        Controls.Add(footer);

        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F5) RefreshGameStatus();
            if (e.KeyCode == Keys.F1)
                MessageBox.Show("The Arsenal reads the public launch weapon catalogue and exports local JSON presets. Applying items inside the campaign is not implemented for this executable build.", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        LoadCatalog();
        _poll.Tick += (_, _) => RefreshGameStatus();
        _poll.Start();
        RefreshGameStatus();
    }

    private Control BuildArsenalPanel()
    {
        var group = new GroupBox
        {
            Text = "ARSENAL  /  WEAPON & LOADOUT BUILDER",
            ForeColor = Color.FromArgb(110, 190, 180),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Width = 930,
            Height = 570,
            Padding = new Padding(14, 14, 14, 10),
            Margin = new Padding(0, 0, 0, 16)
        };

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

        StyleInput(_search);
        _search.PlaceholderText = "Search weapon...";
        _search.TextChanged += (_, _) => RefreshWeaponList();
        AddField(root, 0, "Search", _search);

        _category.DropDownStyle = ComboBoxStyle.DropDownList;
        StyleInput(_category);
        _category.SelectedIndexChanged += (_, _) => RefreshWeaponList();
        AddField(root, 1, "Category", _category);

        _weapons.Dock = DockStyle.Fill;
        _weapons.BackColor = Color.FromArgb(27, 32, 38);
        _weapons.ForeColor = Color.Gainsboro;
        _weapons.BorderStyle = BorderStyle.FixedSingle;
        _weapons.Font = new Font("Segoe UI", 10F);
        _weapons.SelectedIndexChanged += (_, _) => UpdateWeaponInfo();
        root.Controls.Add(_weapons, 0, 2);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _weaponInfo.Dock = DockStyle.Fill;
        _weaponInfo.ForeColor = Color.FromArgb(185, 198, 205);
        _weaponInfo.TextAlign = ContentAlignment.MiddleLeft;
        _weaponInfo.Padding = new Padding(8);
        _weaponInfo.Text = "Select a weapon to view catalogue details.";
        right.Controls.Add(_weaponInfo, 0, 0);

        _attachments.Dock = DockStyle.Fill;
        _attachments.CheckOnClick = true;
        _attachments.BackColor = Color.FromArgb(27, 32, 38);
        _attachments.ForeColor = Color.Gainsboro;
        _attachments.BorderStyle = BorderStyle.FixedSingle;
        _attachments.Items.AddRange(_attachmentTypes);
        right.Controls.Add(_attachments, 0, 1);
        root.Controls.Add(right, 1, 2);

        _loadoutName.Text = "My loadout";
        StyleInput(_loadoutName);
        AddField(root, 3, "Preset name", _loadoutName);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        var export = MakeButton("Export JSON", Color.FromArgb(40, 95, 88), 135);
        export.Click += (_, _) => ExportLoadout();
        var clear = MakeButton("Clear slots", Color.FromArgb(48, 54, 61), 125);
        clear.Click += (_, _) => { for (var i = 0; i < _attachments.Items.Count; i++) _attachments.SetItemChecked(i, false); };
        buttons.Controls.AddRange([export, clear]);
        root.Controls.Add(buttons, 1, 4);

        _catalogStatus.Dock = DockStyle.Fill;
        _catalogStatus.ForeColor = Color.FromArgb(145, 155, 165);
        _catalogStatus.TextAlign = ContentAlignment.MiddleLeft;
        root.Controls.Add(_catalogStatus, 0, 5);
        root.SetColumnSpan(_catalogStatus, 2);

        var disclaimer = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(145, 155, 165),
            Text = "Catalog reflects official Multiplayer/DMZ launch data. Campaign mission availability and actual game asset IDs are unverified.",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 8.5f)
        };
        root.Controls.Add(disclaimer, 0, 6);
        root.SetColumnSpan(disclaimer, 2);

        group.Controls.Add(root);
        return group;
    }

    private Control BuildFeaturePanel(string name, string[] features)
    {
        var group = new GroupBox
        {
            Text = name,
            ForeColor = Color.FromArgb(110, 190, 180),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Width = 930,
            Height = features.Length * 39 + 42,
            Padding = new Padding(14, 12, 14, 8),
            Margin = new Padding(0, 0, 0, 14)
        };
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = features.Length };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        foreach (var feature in features)
        {
            grid.Controls.Add(new Label { Text = feature, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro }, 0, grid.RowCount - features.Length + Array.IndexOf(features, feature));
            var state = new Label { Text = "NOT AVAILABLE", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(145, 150, 155), BackColor = Color.FromArgb(35, 40, 46), Margin = new Padding(4, 5, 4, 5) };
            grid.Controls.Add(state, 1, Array.IndexOf(features, feature));
        }
        group.Controls.Add(grid);
        return group;
    }

    private void LoadCatalog()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "ArsenalCatalog.json");
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            _catalog = document.RootElement.GetProperty("weapons").EnumerateArray().Select(item => new WeaponEntry(
                item.GetProperty("id").GetString() ?? "",
                item.GetProperty("name").GetString() ?? "",
                item.GetProperty("category").GetString() ?? "",
                item.TryGetProperty("apex", out var apex) && apex.ValueKind == JsonValueKind.String ? apex.GetString() : null
            )).ToList();

            _category.Items.Add("All categories");
            foreach (var category in _catalog.Select(w => w.Category).Distinct().OrderBy(x => x))
                _category.Items.Add(category);
            _category.SelectedIndex = 0;
            _catalogStatus.Text = $"CATALOG LOADED  /  {_catalog.Count} weapons";
            RefreshWeaponList();
        }
        catch (Exception ex)
        {
            _catalogStatus.Text = "CATALOG ERROR";
            MessageBox.Show($"Could not load ArsenalCatalog.json.\n{ex.Message}", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void RefreshWeaponList()
    {
        var category = _category.SelectedItem?.ToString() ?? "All categories";
        var search = _search.Text.Trim();
        var filtered = _catalog.Where(w =>
            (category == "All categories" || w.Category == category) &&
            (search.Length == 0 || w.Name.Contains(search, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(w => w.Name).ToList();

        _weapons.BeginUpdate();
        _weapons.Items.Clear();
        foreach (var weapon in filtered) _weapons.Items.Add(weapon);
        _weapons.DisplayMember = nameof(WeaponEntry.Name);
        _weapons.EndUpdate();
        if (_weapons.Items.Count > 0) _weapons.SelectedIndex = 0;
        else _weaponInfo.Text = "No matching weapons.";
    }

    private void UpdateWeaponInfo()
    {
        if (_weapons.SelectedItem is not WeaponEntry weapon) return;
        _weaponInfo.Text = $"WEAPON: {weapon.Name}\r\nCLASS: {weapon.Category}\r\nAPEX: {weapon.Apex ?? "No Apex entry in launch catalog"}";
    }

    private void ExportLoadout()
    {
        if (_weapons.SelectedItem is not WeaponEntry weapon)
        {
            MessageBox.Show("Select a weapon first.", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var preset = new
        {
            game = "Call of Duty: Modern Warfare 4",
            targetMode = "single-player campaign (availability unverified)",
            presetName = string.IsNullOrWhiteSpace(_loadoutName.Text) ? "My loadout" : _loadoutName.Text.Trim(),
            weapon = new { weapon.Id, weapon.Name, weapon.Category },
            selectedAttachmentSlots = _attachments.CheckedItems.Cast<string>().ToArray(),
            generatedAtUtc = DateTime.UtcNow,
            note = "Local preset template only. These display names are not internal asset IDs and are not injected into the game."
        };

        using var dialog = new SaveFileDialog { Title = "Export MW4 loadout preset", Filter = "JSON preset (*.json)|*.json", FileName = "mw4-loadout.json" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(preset, new JsonSerializerOptions { WriteIndented = true }));
        MessageBox.Show("Loadout preset exported.", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void RefreshGameStatus()
    {
        using var found = Process.GetProcessesByName("sp26-cod").FirstOrDefault();
        if (found is null)
        {
            _connection.Text = "●  GAME NOT DETECTED";
            _connection.ForeColor = Color.SandyBrown;
            return;
        }
        _connection.Text = $"●  SP26-COD FOUND  /  PID {found.Id}";
        _connection.ForeColor = Color.LightGreen;
    }

    private static void AddField(TableLayoutPanel layout, int row, string labelText, Control input)
    {
        layout.Controls.Add(new Label { Text = labelText, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro }, 0, row);
        layout.Controls.Add(input, 1, row);
    }

    private static void StyleInput(Control input)
    {
        input.Dock = DockStyle.Fill;
        input.BackColor = Color.FromArgb(30, 36, 42);
        input.ForeColor = Color.Gainsboro;
        input.Font = new Font("Segoe UI", 9F);
    }

    private static Button MakeButton(string text, Color color, int width)
    {
        var button = new Button { Text = text, Width = width, Height = 32, FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _poll.Stop();
        _poll.Dispose();
        base.OnFormClosed(e);
    }

    private sealed record WeaponEntry(string Id, string Name, string Category, string? Apex)
    {
        public override string ToString() => Name;
    }
}
