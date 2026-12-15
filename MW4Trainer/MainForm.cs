using System.Diagnostics;
using System.Drawing;
using System.Text.Json;

namespace MW4Trainer;

public sealed class MainForm : Form
{
    private readonly Label _connection = new();
    private readonly System.Windows.Forms.Timer _poll = new() { Interval = 1500 };
    private readonly ComboBox _weaponSlot = new();
    private readonly ComboBox _weaponClass = new();
    private readonly CheckedListBox _attachments = new();
    private readonly TextBox _loadoutName = new();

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
        MinimumSize = new Size(800, 700);
        Size = new Size(940, 850);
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
        _connection.Location = new Point(700, 27);
        header.Controls.AddRange([title, subtitle, _connection]);
        Controls.Add(header);

        var notice = new Label
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(18, 10, 18, 6),
            Text = "DEVELOPMENT BUILD: loadout editor saves presets; in-game weapon injection needs a verified campaign adapter.",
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
        {
            var group = new GroupBox
            {
                Text = section.Group,
                ForeColor = Color.FromArgb(110, 190, 180),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Width = 850,
                Height = section.Features.Length * 39 + 42,
                Padding = new Padding(14, 12, 14, 8),
                Margin = new Padding(0, 0, 0, 14)
            };

            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = section.Features.Length };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));

            foreach (var feature in section.Features)
            {
                var label = new Label
                {
                    Text = feature,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Color.Gainsboro,
                    Font = new Font("Segoe UI", 9.5f)
                };
                var state = new Label
                {
                    Text = "NOT AVAILABLE",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.FromArgb(145, 150, 155),
                    BackColor = Color.FromArgb(35, 40, 46),
                    Margin = new Padding(4, 5, 4, 5)
                };
                grid.Controls.Add(label);
                grid.Controls.Add(state);
            }

            group.Controls.Add(grid);
            scroll.Controls.Add(group);
        }

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Color.FromArgb(23, 29, 35) };
        var help = new Label
        {
            Dock = DockStyle.Fill,
            Text = "F1  Help     |     F5  Re-scan game     |     Campaign/offline use only",
            ForeColor = Color.FromArgb(140, 155, 165),
            TextAlign = ContentAlignment.MiddleCenter
        };
        footer.Controls.Add(help);
        Controls.Add(footer);

        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F5) RefreshGameStatus();
            if (e.KeyCode == Keys.F1)
                MessageBox.Show("The arsenal page currently builds and exports loadout presets. Applying them inside the game is not yet implemented.", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        _poll.Tick += (_, _) => RefreshGameStatus();
        _poll.Start();
        RefreshGameStatus();
    }

    private Control BuildArsenalPanel()
    {
        var group = new GroupBox
        {
            Text = "ARSENAL  /  LOADOUT BUILDER",
            ForeColor = Color.FromArgb(110, 190, 180),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Width = 850,
            Height = 330,
            Padding = new Padding(14, 14, 14, 10),
            Margin = new Padding(0, 0, 0, 16)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));

        _loadoutName.Text = "My loadout";
        StyleInput(_loadoutName);
        AddField(layout, 0, "Preset name", _loadoutName);

        _weaponSlot.DropDownStyle = ComboBoxStyle.DropDownList;
        _weaponSlot.Items.AddRange(["Primary weapon", "Secondary weapon"]);
        _weaponSlot.SelectedIndex = 0;
        StyleInput(_weaponSlot);
        AddField(layout, 1, "Weapon slot", _weaponSlot);

        _weaponClass.DropDownStyle = ComboBoxStyle.DropDownList;
        _weaponClass.Items.AddRange(["Assault rifle", "SMG", "Shotgun", "LMG", "Marksman rifle", "Sniper rifle", "Pistol", "Melee"]);
        _weaponClass.SelectedIndex = 0;
        StyleInput(_weaponClass);
        AddField(layout, 2, "Weapon class", _weaponClass);

        var attachLabel = new Label { Text = "Attachments (preset fields)", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gainsboro };
        layout.Controls.Add(attachLabel, 0, 3);

        _attachments.Dock = DockStyle.Fill;
        _attachments.CheckOnClick = true;
        _attachments.BackColor = Color.FromArgb(27, 32, 38);
        _attachments.ForeColor = Color.Gainsboro;
        _attachments.BorderStyle = BorderStyle.FixedSingle;
        _attachments.Items.AddRange(["Optic / sight", "Muzzle", "Barrel", "Underbarrel / grip", "Magazine", "Stock", "Rear grip", "Laser", "Ammunition type"]);
        layout.Controls.Add(_attachments, 1, 3);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        var save = new Button { Text = "Export loadout JSON", Width = 180, Height = 32, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(40, 95, 88), ForeColor = Color.White };
        save.FlatAppearance.BorderSize = 0;
        save.Click += (_, _) => ExportLoadout();
        var clear = new Button { Text = "Clear attachments", Width = 155, Height = 32, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(48, 54, 61), ForeColor = Color.White };
        clear.FlatAppearance.BorderSize = 0;
        clear.Click += (_, _) => { for (var i = 0; i < _attachments.Items.Count; i++) _attachments.SetItemChecked(i, false); };
        buttons.Controls.AddRange([save, clear]);
        layout.Controls.Add(buttons, 1, 4);

        var footnote = new Label
        {
            Text = "Preset editor only — exact MW4 weapon IDs and attachment names await build-specific verification.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(145, 155, 165),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 8.5f)
        };
        layout.Controls.Add(footnote, 0, 5);
        layout.SetColumnSpan(footnote, 2);

        group.Controls.Add(layout);
        return group;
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

    private void ExportLoadout()
    {
        var preset = new
        {
            game = "Call of Duty: Modern Warfare 4",
            mode = "single-player",
            name = string.IsNullOrWhiteSpace(_loadoutName.Text) ? "My loadout" : _loadoutName.Text.Trim(),
            slot = _weaponSlot.SelectedItem?.ToString(),
            weaponClass = _weaponClass.SelectedItem?.ToString(),
            attachments = _attachments.CheckedItems.Cast<string>().ToArray(),
            note = "Template only. Weapon IDs and in-game application are not yet mapped."
        };

        using var dialog = new SaveFileDialog
        {
            Title = "Export MW4 loadout preset",
            Filter = "JSON preset (*.json)|*.json",
            FileName = "mw4-loadout.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(preset, new JsonSerializerOptions { WriteIndented = true }));
        MessageBox.Show("Loadout preset exported.", "MW4 Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void RefreshGameStatus()
    {
        // Screenshot confirms the executable filename: sp26-cod.exe (process name omits .exe).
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

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _poll.Stop();
        _poll.Dispose();
        base.OnFormClosed(e);
    }
}
