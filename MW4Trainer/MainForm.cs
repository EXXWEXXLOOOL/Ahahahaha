using System.Diagnostics;
using System.Drawing;

namespace MW4Trainer;

public sealed class MainForm : Form
{
    private readonly Label _connection = new();
    private readonly System.Windows.Forms.Timer _poll = new() { Interval = 1500 };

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
        MinimumSize = new Size(780, 650);
        Size = new Size(900, 760);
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
        _connection.Location = new Point(640, 27);
        header.Controls.AddRange([title, subtitle, _connection]);
        Controls.Add(header);

        var notice = new Label
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(18, 10, 18, 6),
            Text = "UI SCAFFOLD: feature switches are placeholders until a verified MW4 campaign adapter is available.",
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

        foreach (var section in Sections)
        {
            var group = new GroupBox
            {
                Text = section.Group,
                ForeColor = Color.FromArgb(110, 190, 180),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Width = 820,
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

        _poll.Tick += (_, _) => RefreshGameStatus();
        _poll.Start();
        RefreshGameStatus();
    }

    private void RefreshGameStatus()
    {
        // Candidate process names only; verify the actual executable before implementing a game adapter.
        var found = new[] { "cod", "ModernWarfare4" }
            .SelectMany(Process.GetProcessesByName)
            .FirstOrDefault();

        if (found is null)
        {
            _connection.Text = "●  GAME NOT DETECTED";
            _connection.ForeColor = Color.SandyBrown;
            return;
        }

        _connection.Text = $"●  PROCESS FOUND  /  PID {found.Id}";
        _connection.ForeColor = Color.LightGreen;
        found.Dispose();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _poll.Stop();
        _poll.Dispose();
        base.OnFormClosed(e);
    }
}
