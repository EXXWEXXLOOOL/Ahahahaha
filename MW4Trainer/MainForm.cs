using System.Diagnostics;
using System.Drawing;
using System.Text.Json;
using System.Security.Cryptography;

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
    private readonly Dictionary<string, CheckBox> _featureChecks = new();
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
        ("EXTRAS", ["Free camera", "FOV override"])
    ];

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public MainForm()
    {
        Text = "MW4 // SINGLE PLAYER TRAINER";
        MinimumSize = new Size(940, 760);
        Size = new Size(1080, 960);
        BackColor = Color.FromArgb(15, 18, 22);
        ForeColor = Color.Gainsboro;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;

        var header = new Panel { Dock = DockStyle.Top, Height = 105, BackColor = Color.FromArgb(23, 29, 35) };
        header.Controls.Add(new Label { Text = "MODERN WARFARE 4", Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.FromArgb(235, 240, 244), AutoSize = true, Location = new Point(22, 12) });
        header.Controls.Add(new Label { Text = "SINGLE PLAYER TRAINER  /  PROFILE BUILDER", ForeColor = Color.FromArgb(125, 150, 160), AutoSize = true, Location = new Point(25, 53) });
        _connection.Text = "●  GAME NOT DETECTED";
        _connection.ForeColor = Color.SandyBrown;
        _connection.AutoSize = true;
        _connection.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _connection.Location = new Point(820, 30);
        header.Controls.Add(_connection);
        var diagnostics = MakeButton("Build check / report", Color.FromArgb(65, 75, 88), 150);
        diagnostics.Location = new Point(820, 62);
        diagnostics.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        diagnostics.Click += (_, _) => CheckExecutableAndExportReport();
        header.Controls.Add(diagnostics);
        Controls.Add(header);

        var notice = new Label
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(18, 7, 18, 7),
            Text = "OFFLINE PROFILE MODE: options below are saved as presets only. No game memory is modified; this executable build has no validated gameplay adapter.",
            ForeColor = Color.FromArgb(235, 190, 110),
            BackColor = Color.FromArgb(43, 35, 24),
            TextAlign = ContentAlignment.MiddleLeft
        };
        Controls.Add(notice);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = Color.FromArgb(23, 29, 35) };
        footer.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = "F1 Help   |   F5 Re-scan game   |   F6 Save profile   |   F7 Load profile",
            ForeColor = Color.FromArgb(140, 155, 165),
            TextAlign = ContentAlignment.MiddleCenter
        });
        Controls.Add(footer);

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

        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F5) RefreshGameStatus();
            if (e.KeyCode == Keys.F6) SaveProfile();
            if (e.KeyCode == Keys.F7) LoadProfile();
            if (e.KeyCode == Keys.F1)
                MessageBox.Show("This build manages local loadout and feature presets. It detects sp26-cod.exe but does not write to its memory or apply gameplay changes. Profile options are preparation only until a compatible campaign adapter is independently validated.", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            Width = 970,
            Height = 575,
            Padding = new Padding(14, 14, 14, 10),
            Margin = new Padding(0, 0, 0, 16)
        };

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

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
        var export = MakeButton("Export loadout", Color.FromArgb(40, 95, 88), 145);
        export.Click += (_, _) => ExportLoadout();
        var clear = MakeButton("Clear slots", Color.FromArgb(48, 54, 61), 125);
        clear.Click += (_, _) => ClearAttachmentSlots();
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
            Text = "Official Multiplayer/DMZ launch catalogue. Campaign availability and internal game asset IDs are unverified. Slots are categories, not individual attachments.",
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
            Text = name + "  /  PROFILE OPTIONS",
            ForeColor = Color.FromArgb(110, 190, 180),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Width = 970,
            Height = features.Length * 38 + 46,
            Padding = new Padding(14, 12, 14, 8),
            Margin = new Padding(0, 0, 0, 14)
        };
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = features.Length };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        for (var index = 0; index < features.Length; index++)
        {
            var feature = features[index];
            var check = new CheckBox
            {
                Text = feature,
                Dock = DockStyle.Fill,
                ForeColor = Color.Gainsboro,
                CheckAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };
            _featureChecks[feature] = check;
            grid.Controls.Add(check, 0, index);
            grid.Controls.Add(new Label
            {
                Text = "PRESET ONLY",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(145, 150, 155),
                BackColor = Color.FromArgb(35, 40, 46),
                Margin = new Padding(4, 5, 4, 5)
            }, 1, index);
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

            _category.Items.Clear();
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

        var preset = new LoadoutPreset(
            "Call of Duty: Modern Warfare 4",
            "single-player campaign (availability unverified)",
            string.IsNullOrWhiteSpace(_loadoutName.Text) ? "My loadout" : _loadoutName.Text.Trim(),
            new WeaponPreset(weapon.Id, weapon.Name, weapon.Category),
            _attachments.CheckedItems.Cast<string>().ToArray(),
            DateTime.UtcNow,
            "Local preset template only; not injected into the game."
        );

        using var dialog = new SaveFileDialog { Title = "Export MW4 loadout preset", Filter = "JSON preset (*.json)|*.json", FileName = "mw4-loadout.json" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(preset, JsonOptions));
        MessageBox.Show("Loadout preset exported.", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void SaveProfile()
    {
        var profile = new TrainerProfile(
            "MW4 Single Player Trainer",
            1,
            _loadoutName.Text,
            (_weapons.SelectedItem as WeaponEntry) is { } weapon ? new WeaponPreset(weapon.Id, weapon.Name, weapon.Category) : null,
            _attachments.CheckedItems.Cast<string>().ToArray(),
            _featureChecks.Where(pair => pair.Value.Checked).Select(pair => pair.Key).ToArray(),
            DateTime.UtcNow
        );

        using var dialog = new SaveFileDialog { Title = "Save trainer profile", Filter = "MW4 profile (*.json)|*.json", FileName = "mw4-profile.json" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(profile, JsonOptions));
        MessageBox.Show("Profile saved. These are local presets, not active game modifications.", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void LoadProfile()
    {
        using var dialog = new OpenFileDialog { Title = "Load trainer profile", Filter = "MW4 profile (*.json)|*.json" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var profile = JsonSerializer.Deserialize<TrainerProfile>(File.ReadAllText(dialog.FileName))
                ?? throw new InvalidDataException("Profile file is empty or invalid.");

            _loadoutName.Text = profile.PresetName ?? "My loadout";
            ClearAttachmentSlots();
            foreach (var slot in profile.AttachmentSlots ?? [])
            {
                var index = _attachments.Items.IndexOf(slot);
                if (index >= 0) _attachments.SetItemChecked(index, true);
            }

            foreach (var pair in _featureChecks)
                pair.Value.Checked = profile.EnabledProfileOptions?.Contains(pair.Key, StringComparer.OrdinalIgnoreCase) == true;

            if (profile.Weapon is not null)
            {
                var found = _catalog.FirstOrDefault(item => item.Id == profile.Weapon.Id);
                if (found is not null)
                {
                    _search.Clear();
                    _category.SelectedItem = "All categories";
                    _weapons.SelectedItem = _weapons.Items.Cast<object>().FirstOrDefault(item => item is WeaponEntry entry && entry.Id == found.Id);
                }
            }

            MessageBox.Show("Profile loaded. Options remain preset-only and have not been applied to the game.", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load profile.\n{ex.Message}", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ClearAttachmentSlots()
    {
        for (var i = 0; i < _attachments.Items.Count; i++)
            _attachments.SetItemChecked(i, false);
    }

    private void CheckExecutableAndExportReport()
    {
        const string observedHash = "69BCA6D6E9DD874D0E9B194A300F1DDF9FFC264B1081F78E0E4E7D7FF4C0408E";
        const string toolkitHash = "b658c6b3096841240a12ccd820f65a6517fe3be63b5489ed9ee55628d4eb3475";
        using var picker = new OpenFileDialog
        {
            Title = "Select sp26-cod.exe for read-only compatibility check",
            Filter = "Game executable (sp26-cod.exe)|sp26-cod.exe|Executable (*.exe)|*.exe",
            FileName = "sp26-cod.exe"
        };
        if (picker.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var info = new FileInfo(picker.FileName);
            using var executableStream = File.OpenRead(picker.FileName);
            var hash = Convert.ToHexString(SHA256.HashData(executableStream));
            var result = hash.Equals(toolkitHash, StringComparison.OrdinalIgnoreCase)
                ? "MATCHES_PUBLIC_TOOLKIT_HASH"
                : hash.Equals(observedHash, StringComparison.OrdinalIgnoreCase)
                    ? "KNOWN_BUILD_MISMATCH"
                    : "UNSUPPORTED_OR_UNVERIFIED_BUILD";
            var report = new
            {
                Application = "MW4 Single Player Trainer",
                CheckedAtUtc = DateTime.UtcNow,
                ExecutablePath = info.FullName,
                FileSizeBytes = info.Length,
                LastWriteTimeUtc = info.LastWriteTimeUtc,
                Sha256 = hash,
                PublicToolkitReferenceHash = toolkitHash,
                UserProvidedObservedHash = observedHash,
                CompatibilityResult = result,
                GameProcessDetected = Process.GetProcessesByName("sp26-cod").Any(),
                Important = "Hash comparison only. A matching fingerprint is not proof that gameplay modification is safe or supported. No process memory was read or changed."
            };

            using var save = new SaveFileDialog
            {
                Title = "Save compatibility diagnostic report",
                Filter = "JSON report (*.json)|*.json",
                FileName = "mw4-compatibility-report.json"
            };
            if (save.ShowDialog(this) != DialogResult.OK) return;
            File.WriteAllText(save.FileName, JsonSerializer.Serialize(report, JsonOptions));

            MessageBox.Show(
                $"SHA-256: {hash}\r\nResult: {result}\r\n\r\nDiagnostic report saved. This is a fingerprint comparison only; it does not validate an in-game adapter.",
                "MW4 Compatibility Check",
                MessageBoxButtons.OK,
                result == "MATCHES_PUBLIC_TOOLKIT_HASH" ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not inspect executable: {ex.Message}", "MW4 Compatibility Check", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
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

    private sealed record WeaponPreset(string Id, string Name, string Category);
    private sealed record LoadoutPreset(string Game, string TargetMode, string PresetName, WeaponPreset Weapon, string[] SelectedAttachmentSlots, DateTime GeneratedAtUtc, string Note);
    private sealed record TrainerProfile(string Product, int SchemaVersion, string PresetName, WeaponPreset? Weapon, string[]? AttachmentSlots, string[]? EnabledProfileOptions, DateTime SavedAtUtc);
}
