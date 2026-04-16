using ParkVisionAI.Shared.Models;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace ParkVisionAI.Dashboard;

public partial class Form1 : Form
{
    // ── Change this if your API runs on a different port ──────────────────────
    private const string ApiBase = "http://localhost:5041";

    private readonly HttpClient _http = new();

    // Controls declared here (no designer file needed)
    private Label lblTitle = null!;
    private Label lblStatus = null!;
    private ListBox lstSlots = null!;
    private Button btnRefresh = null!;
    private Button btnEnter = null!;
    private Button btnExit = null!;
    private Panel panelTop = null!;
    private Panel panelBottom = null!;

    public Form1()
    {
        InitializeComponent();
        BuildUI();
        _ = LoadSlotsAsync(); // fire-and-forget on startup
    }

    // ─── Build UI programmatically (no .Designer.cs needed) ──────────────────
    private void BuildUI()
    {
        // Form
        Text = "ParkVisionAI — Parking Dashboard";
        Size = new Size(480, 520);
        MinimumSize = new Size(400, 440);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9f);

        // Top panel
        panelTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.FromArgb(30, 80, 160),
            Padding = new Padding(12, 0, 0, 0)
        };

        lblTitle = new Label
        {
            Text = "🅿  ParkVisionAI Dashboard",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        panelTop.Controls.Add(lblTitle);

        // Slot list
        lstSlots = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10f),
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            SelectionMode = SelectionMode.None,
            Margin = new Padding(12)
        };

        // Wrap ListBox in a padded panel
        var panelList = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 8, 12, 8),
            BackColor = Color.FromArgb(245, 247, 250)
        };
        panelList.Controls.Add(lstSlots);

        // Status label
        lblStatus = new Label
        {
            Text = "Loading...",
            Dock = DockStyle.Top,
            Height = 24,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.DimGray,
            Font = new Font("Segoe UI", 8.5f),
            Padding = new Padding(14, 0, 0, 0)
        };

        // Bottom panel with buttons
        panelBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            BackColor = Color.FromArgb(235, 240, 248),
            Padding = new Padding(12, 10, 12, 10)
        };

        btnRefresh = MakeButton("↻  Refresh", Color.FromArgb(30, 80, 160));
        btnEnter = MakeButton("🚗  Enter", Color.FromArgb(34, 139, 34));
        btnExit = MakeButton("🚪  Exit", Color.FromArgb(180, 50, 50));

        btnRefresh.Click += async (_, _) => await LoadSlotsAsync();
        btnEnter.Click += async (_, _) => await ParkingEnterAsync();
        btnExit.Click += async (_, _) => await ParkingExitAsync();

        // Flow buttons left to right
        var flowButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = false
        };
        flowButtons.Controls.AddRange(new Control[] { btnEnter, btnExit, btnRefresh });
        panelBottom.Controls.Add(flowButtons);

        // Assemble form
        Controls.Add(panelList);
        Controls.Add(lblStatus);
        Controls.Add(panelBottom);
        Controls.Add(panelTop);
    }

    private static Button MakeButton(string text, Color back)
    {
        return new Button
        {
            Text = text,
            Height = 34,
            Width = 120,
            Margin = new Padding(0, 0, 8, 0),
            BackColor = back,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
    }

    // ─── API calls ────────────────────────────────────────────────────────────

    private async Task LoadSlotsAsync()
    {
        SetStatus("Fetching slots...", Color.DimGray);
        try
        {
            var slots = await _http.GetFromJsonAsync<List<ParkingSlot>>($"{ApiBase}/api/parking/slots");
            lstSlots.Items.Clear();

            if (slots is null || slots.Count == 0)
            {
                lstSlots.Items.Add("  No slots found.");
                SetStatus("No slots returned by API.", Color.DarkOrange);
                return;
            }

            int free = 0;
            foreach (var slot in slots)
            {
                string icon = slot.IsOccupied ? "🔴" : "🟢";
                string status = slot.IsOccupied ? "OCCUPIED" : "FREE    ";
                lstSlots.Items.Add($"  {icon}  Slot {slot.SlotNumber}   —   {status}");
                if (!slot.IsOccupied) free++;
            }

            SetStatus($"✔  {slots.Count} slots loaded  |  {free} free  |  {slots.Count - free} occupied", Color.DarkGreen);
        }
        catch (Exception ex)
        {
            lstSlots.Items.Clear();
            lstSlots.Items.Add("  ⚠  Could not connect to API.");
            lstSlots.Items.Add($"  {ex.Message}");
            SetStatus("Connection failed. Is the API running?", Color.Crimson);
        }
    }

    private async Task ParkingEnterAsync()
    {
        SetStatus("Sending vehicle entry...", Color.DimGray);
        try
        {
            var response = await _http.PostAsync($"{ApiBase}/api/parking/enter", new StringContent("", Encoding.UTF8, "application/json"));
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(json);
                string msg = doc.RootElement.GetProperty("message").GetString() ?? "Vehicle entered.";
                SetStatus($"✔  {msg}", Color.DarkGreen);
            }
            else
            {
                using var doc = JsonDocument.Parse(json);
                string msg = doc.RootElement.TryGetProperty("message", out var m) ? m.GetString()! : "Entry failed.";
                SetStatus($"⚠  {msg}", Color.DarkOrange);
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Error: {ex.Message}", Color.Crimson);
        }
        await LoadSlotsAsync();
    }

    private async Task ParkingExitAsync()
    {
        SetStatus("Processing vehicle exit...", Color.DimGray);
        try
        {
            var response = await _http.PostAsync($"{ApiBase}/api/parking/exit", new StringContent("", Encoding.UTF8, "application/json"));
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(json);
                string msg = doc.RootElement.GetProperty("message").GetString() ?? "Vehicle exited.";
                SetStatus($"✔  {msg}", Color.DarkGreen);
            }
            else
            {
                using var doc = JsonDocument.Parse(json);
                string msg = doc.RootElement.TryGetProperty("message", out var m) ? m.GetString()! : "Exit failed.";
                SetStatus($"⚠  {msg}", Color.DarkOrange);
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Error: {ex.Message}", Color.Crimson);
        }
        await LoadSlotsAsync();
    }

    private void SetStatus(string text, Color color)
    {
        if (lblStatus.InvokeRequired)
            lblStatus.Invoke(() => { lblStatus.Text = text; lblStatus.ForeColor = color; });
        else
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = color;
        }
    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }
}
