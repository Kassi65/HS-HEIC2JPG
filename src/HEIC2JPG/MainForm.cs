using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using HubeSoft.Design;
using Microsoft.Win32;
using static HubeSoft.Heic2Jpg.Texte;

namespace HubeSoft.Heic2Jpg
{
    /// <summary>
    /// Hauptfenster. Aufbau von oben nach unten:
    /// Menüzeile · Kopfbereich · Karte „Fotos“ (Werkzeugleiste + Liste bzw. Ablagefläche) ·
    /// Karte „Einstellungen“ (Raster: Bezeichnung | Eingabe) · Aktionsleiste (Status, Fortschritt, Hauptknopf).
    /// Alle Zeilen liegen in TableLayoutPanels: Elemente mit Anchor = Left werden darin vertikal mittig ausgerichtet.
    /// </summary>
    internal sealed class MainForm : Form
    {
        private static readonly string[] Extensions = { ".heic", ".heif" };

        /// <summary>Verständliche Qualitätsstufe mit dem zugehörigen ImageMagick-Wert (-quality 1–100).</summary>
        private sealed class QualityLevel
        {
            private readonly string key;
            public QualityLevel(string key, int value) { this.key = key; Value = value; }
            public int Value { get; }
            public string Hint => T("Hinweis_" + key);
            public override string ToString() => T("Stufe_" + key);
        }

        // Größenangaben gemessen an einem 12-MP-iPhone-Foto, relativ zu „Sehr hoch“.
        // Über 92 wächst die Datei stark (95: +40 %, 100: fast dreifach), ohne sichtbaren Gewinn.
        private static readonly QualityLevel[] QualityLevels =
        {
            new QualityLevel("Niedrig", 60),
            new QualityLevel("Mittel", 75),
            new QualityLevel("Hoch", 85),
            new QualityLevel("SehrHoch", 92),
        };
        private const int DefaultQualityIndex = 3;

        /// <summary>Ein Listeneintrag: Quelldatei, Statusart und ob sie bereits umgewandelt wurde.</summary>
        private sealed class Entry
        {
            public Entry(string path) { Path = path; }
            public string Path { get; }
            public StatusKind Kind { get; set; } = StatusKind.Ready;
            /// <summary>Statustext; als Funktion, damit er einem Sprachwechsel folgt.</summary>
            public Func<string> Status { get; set; } = () => T("Ergebnis_Bereit");
            public bool Done => Kind == StatusKind.Ok;
        }

        private readonly Converter converter;
        private readonly string[] startPaths;
        private readonly HashSet<string> known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Menü
        private readonly MenuStrip menu = new MenuStrip();
        // Beschriftungen setzt ApplyTexts() („&“ = Tastenkürzel, je Sprache nur einmal vergeben)
        private readonly ToolStripMenuItem mnuTheme = new ToolStripMenuItem();
        private readonly ToolStripMenuItem mnuSystem = new ToolStripMenuItem { Tag = ThemeMode.System };
        private readonly ToolStripMenuItem mnuLight = new ToolStripMenuItem { Tag = ThemeMode.Hell };
        private readonly ToolStripMenuItem mnuDark = new ToolStripMenuItem { Tag = ThemeMode.Dunkel };
        private readonly SprachMenu mnuLanguage = new SprachMenu();
        private readonly ToolStripMenuItem mnuAbout = new ToolStripMenuItem();

        // Kopf und Layout
        private readonly HeaderBanner header = new HeaderBanner();
        private readonly TableLayoutPanel root = new TableLayoutPanel();
        private readonly CardPanel listCard = new CardPanel();
        private readonly CardTable settingsCard = new CardTable();

        // Karte „Fotos“
        private readonly Label lblListTitle = new Label { AutoSize = true, UseMnemonic = false };
        private readonly Label lblCount = new Label { AutoSize = true, UseMnemonic = false };
        private readonly Button btnAdd = new Button();
        private readonly Button btnRemove = new Button();
        private readonly Button btnClear = new Button();
        private readonly SmoothListView list = new SmoothListView();
        private readonly DropZone dropZone = new DropZone();

        // Karte „Einstellungen“
        private readonly Label lblTarget = new Label { AutoSize = true };
        private readonly RadioButton rbOriginal = new RadioButton { AutoSize = true, Checked = true };
        private readonly RadioButton rbOther = new RadioButton { AutoSize = true };
        private readonly TextBox txtTarget = new TextBox { Enabled = false, BorderStyle = BorderStyle.FixedSingle };
        private readonly Button btnTarget = new Button();
        private readonly Label lblQuality = new Label { AutoSize = true };
        private readonly ComboBox cboQuality = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label lblQualityHint = new Label { AutoSize = true, UseMnemonic = false };
        private readonly Label lblOptions = new Label { AutoSize = true };
        private readonly CheckBox chkOverwrite = new CheckBox { AutoSize = true };

        // Aktionsleiste
        private readonly Label lblStatus = new Label { AutoSize = true, UseMnemonic = false };
        private readonly SlimProgressBar progress = new SlimProgressBar();
        private readonly Button btnStart = new Button();

        private Func<string> statusText = () => "";   // Text der Statuszeile, folgt einem Sprachwechsel

        private ThemeMode themeMode;
        private Palette palette = Palette.Light;
        private CancellationTokenSource cts;   // != null, solange eine Umwandlung läuft
        private bool closeWhenDone;
        private int textPad;                   // Innenabstand des Textes in Listenzellen und Spaltenköpfen

        private bool Running => cts != null;

        public MainForm(Converter converter, string[] startPaths)
        {
            this.converter = converter;
            this.startPaths = startPaths ?? new string[0];
            themeMode = Settings.LoadTheme();
            palette = ThemeHelper.Resolve(themeMode);
            BuildUi();
            ApplyTexts();
            WireEvents();
            UpdateUi();
        }

        /// <summary>Rechnet eine für 10 pt bei 96 dpi gedachte Pixelgröße auf Schrift und Bildschirm um.</summary>
        private int S(int px) => (int)Math.Round(px * DeviceDpi / 96f * Font.SizeInPoints / 10f);

        // ------------------------------------------------------------------ Aufbau

        private void BuildUi()
        {
            // Systemschrift (folgt der Windows-Einstellung „Textgröße“), mindestens 10 pt
            Font = ThemeHelper.CreateBaseFont();
            AutoScaleMode = AutoScaleMode.None;   // skaliert wird über S() passend zu Schrift und DPI
            Size = new Size(S(1000), S(760));
            MinimumSize = new Size(S(880), S(640));
            StartPosition = FormStartPosition.CenterScreen;
            AllowDrop = true;
            textPad = S(12);
            Icon appIcon = LoadAppIcon(32);
            if (appIcon != null) Icon = appIcon;

            // Menüzeile
            mnuTheme.DropDownItems.AddRange(new ToolStripItem[] { mnuSystem, mnuLight, mnuDark });
            menu.Items.AddRange(new ToolStripItem[] { mnuTheme, mnuLanguage, mnuAbout });
            menu.Font = Font;
            menu.Padding = new Padding(S(8), S(2), 0, S(2));
            MainMenuStrip = menu;

            // Kopfbereich
            header.Dock = DockStyle.Top;
            header.Height = S(76);
            header.Padding = new Padding(S(20), 0, S(20), 0);
            header.Gap = S(14);
            header.Title = AppInfo.Name;
            header.TitleFont = new Font(Font.FontFamily, Font.SizeInPoints + 6f, FontStyle.Bold);
            header.SubtitleFont = Font;
            Icon big = LoadAppIcon(S(44));
            if (big != null) header.Logo = big.ToBitmap();
            header.AllowDrop = true;

            BuildListCard();
            BuildSettingsCard();
            TableLayoutPanel actionBar = BuildActionBar();

            // Hauptraster: Fotos (füllt) · Einstellungen · Aktionsleiste
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowCount = 3;
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.Padding = new Padding(S(20), S(16), S(20), S(16));
            listCard.Dock = DockStyle.Fill;
            listCard.Margin = new Padding(0, 0, 0, S(12));
            settingsCard.Dock = DockStyle.Fill;
            settingsCard.Margin = new Padding(0, 0, 0, S(14));
            actionBar.Dock = DockStyle.Fill;
            actionBar.Margin = Padding.Empty;
            root.Controls.Add(listCard, 0, 0);
            root.Controls.Add(settingsCard, 0, 1);
            root.Controls.Add(actionBar, 0, 2);

            // Reihenfolge wichtig für das Docking: Fill zuerst, Menüzeile zuletzt (ganz oben)
            Controls.Add(root);
            Controls.Add(header);
            Controls.Add(menu);

            // Tab-Reihenfolge = Lesereihenfolge. Bezeichnungen mit Tastenkürzel springen zum nächsten Element.
            int tab = 0;
            foreach (Control c in new Control[] { root, listCard, btnAdd, btnRemove, btnClear, dropZone, list,
                         settingsCard, lblTarget, rbOriginal, rbOther, txtTarget, btnTarget,
                         lblQuality, cboQuality, lblQualityHint, lblOptions, chkOverwrite,
                         actionBar, btnStart })
                c.TabIndex = tab++;
        }

        private void BuildListCard()
        {
            listCard.Radius = S(8);
            listCard.Padding = new Padding(S(16), S(12), S(16), S(16));

            // Werkzeugleiste: Titel · Anzahl · (Abstand) · Knöpfe – alle vertikal mittig
            var toolbar = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 6, RowCount = 1, Margin = Padding.Empty };
            for (int c = 0; c < 6; c++)
                toolbar.ColumnStyles.Add(c == 2 ? new ColumnStyle(SizeType.Percent, 100) : new ColumnStyle(SizeType.AutoSize));
            lblListTitle.Font = new Font(Font.FontFamily, Font.SizeInPoints + 2f, FontStyle.Bold);
            lblListTitle.Anchor = AnchorStyles.Left;
            lblListTitle.Margin = new Padding(0, 0, S(10), 0);
            lblCount.Anchor = AnchorStyles.Left;
            lblCount.Margin = new Padding(0, S(2), 0, 0);
            foreach (Button b in new[] { btnAdd, btnRemove, btnClear }) PrepareButton(b, false);
            btnAdd.Margin = new Padding(S(8), 0, 0, 0);
            btnRemove.Margin = new Padding(S(8), 0, 0, 0);
            btnClear.Margin = new Padding(S(8), 0, 0, 0);
            toolbar.Controls.Add(lblListTitle, 0, 0);
            toolbar.Controls.Add(lblCount, 1, 0);
            toolbar.Controls.Add(new Label { AutoSize = true, Margin = Padding.Empty }, 2, 0);
            toolbar.Controls.Add(btnAdd, 3, 0);
            toolbar.Controls.Add(btnRemove, 4, 0);
            toolbar.Controls.Add(btnClear, 5, 0);

            var spacer = new Panel { Dock = DockStyle.Top, Height = S(12) };

            // Liste und Ablagefläche teilen sich den Platz; sichtbar ist je nach Inhalt eins von beiden
            var host = new Panel { Dock = DockStyle.Fill };
            list.View = View.Details;
            list.FullRowSelect = true;
            list.HideSelection = false;
            list.ShowItemToolTips = true;
            list.BorderStyle = BorderStyle.None;
            list.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            list.Dock = DockStyle.Fill;
            list.AllowDrop = true;
            list.OwnerDraw = true;
            list.SmallImageList = new ImageList { ImageSize = new Size(1, S(34)) };   // bestimmt die Zeilenhöhe
            list.Columns.Add("", S(240));
            list.Columns.Add("", S(380));
            list.Columns.Add("", S(240));

            dropZone.Dock = DockStyle.Fill;
            dropZone.AllowDrop = true;
            dropZone.Radius = S(8);
            dropZone.MainFont = new Font(Font.FontFamily, Font.SizeInPoints + 3f);

            host.Controls.Add(list);
            host.Controls.Add(dropZone);
            listCard.Controls.Add(host);
            listCard.Controls.Add(spacer);
            listCard.Controls.Add(toolbar);
        }

        private void BuildSettingsCard()
        {
            settingsCard.Radius = S(8);
            settingsCard.AutoSize = true;
            settingsCard.Padding = new Padding(S(16), S(12), S(16), S(12));
            settingsCard.ColumnCount = 2;
            settingsCard.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // Bezeichnungen – eine gemeinsame Spalte
            settingsCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));   // Eingaben beginnen alle an derselben Kante
            settingsCard.RowCount = 3;
            for (int i = 0; i < 3; i++) settingsCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var rowMargin = new Padding(0, S(4), 0, S(4));
            foreach (Label l in new[] { lblTarget, lblQuality, lblOptions })
            {
                l.Anchor = AnchorStyles.Left;
                l.Margin = new Padding(0, S(4), S(16), S(4));
            }

            // Zeile 1: Speicherort
            var target = NewRow(4, 2);
            PrepareButton(btnTarget, false);
            txtTarget.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTarget.Margin = new Padding(S(4), 0, S(8), 0);
            rbOriginal.Anchor = rbOther.Anchor = AnchorStyles.Left;
            rbOriginal.Margin = new Padding(0, 0, S(16), 0);
            rbOther.Margin = Padding.Empty;
            btnTarget.Anchor = AnchorStyles.Left;
            btnTarget.Margin = Padding.Empty;
            target.Controls.Add(rbOriginal, 0, 0);
            target.Controls.Add(rbOther, 1, 0);
            target.Controls.Add(txtTarget, 2, 0);
            target.Controls.Add(btnTarget, 3, 0);
            target.Margin = rowMargin;

            // Zeile 2: Qualität mit Erklärung
            var quality = NewRow(2, 1);
            cboQuality.Width = S(130);
            cboQuality.Items.AddRange(QualityLevels);
            cboQuality.SelectedIndex = DefaultQualityIndex;
            cboQuality.Anchor = AnchorStyles.Left;
            cboQuality.Margin = Padding.Empty;
            lblQualityHint.Anchor = AnchorStyles.Left;
            lblQualityHint.Margin = new Padding(S(12), 0, 0, 0);
            quality.Controls.Add(cboQuality, 0, 0);
            quality.Controls.Add(lblQualityHint, 1, 0);
            quality.Margin = rowMargin;

            // Zeile 3: Optionen
            chkOverwrite.Anchor = AnchorStyles.Left;
            chkOverwrite.Margin = rowMargin;

            settingsCard.Controls.Add(lblTarget, 0, 0);
            settingsCard.Controls.Add(target, 1, 0);
            settingsCard.Controls.Add(lblQuality, 0, 1);
            settingsCard.Controls.Add(quality, 1, 1);
            settingsCard.Controls.Add(lblOptions, 0, 2);
            settingsCard.Controls.Add(chkOverwrite, 1, 2);
        }

        private TableLayoutPanel BuildActionBar()
        {
            var bar = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, RowCount = 2 };
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblStatus.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            lblStatus.Margin = new Padding(S(2), 0, 0, S(6));
            progress.Height = S(8);
            progress.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            progress.Margin = new Padding(S(2), 0, S(24), 0);

            PrepareButton(btnStart, true);
            btnStart.Anchor = AnchorStyles.Right;
            btnStart.Margin = Padding.Empty;

            bar.Controls.Add(lblStatus, 0, 0);
            bar.Controls.Add(progress, 0, 1);
            bar.Controls.Add(btnStart, 1, 0);
            bar.SetRowSpan(btnStart, 2);
            return bar;
        }

        /// <summary>Einzeiliges Raster, dessen Elemente vertikal mittig stehen.</summary>
        private static TableLayoutPanel NewRow(int columns, int fillColumn)
        {
            var t = new TableLayoutPanel { AutoSize = true, ColumnCount = columns, RowCount = 1, Dock = DockStyle.Fill };
            for (int i = 0; i < columns; i++)
                t.ColumnStyles.Add(i == fillColumn ? new ColumnStyle(SizeType.Percent, 100) : new ColumnStyle(SizeType.AutoSize));
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            return t;
        }

        private void PrepareButton(Button b, bool primary)
        {
            b.AutoSize = true;
            b.AutoSizeMode = AutoSizeMode.GrowAndShrink;   // nach einem Sprachwechsel auch wieder schmaler
            b.MinimumSize = primary ? new Size(S(210), S(44)) : new Size(0, S(34));
            b.Padding = new Padding(S(10), 0, S(10), 0);
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.Cursor = Cursors.Hand;
            if (primary) b.Font = new Font(Font.FontFamily, Font.SizeInPoints + 1f, FontStyle.Bold);
            b.EnabledChanged += (s, e) => StyleButton(b, primary);
            b.Tag = primary;
        }

        private static Icon LoadAppIcon(int size)
        {
            try
            {
                using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("HubeSoft.Heic2Jpg.app.ico"))
                    return s == null ? null : new Icon(s, size, size);
            }
            catch { return null; }
        }

        /// <summary>Alle Beschriftungen in der aktiven Sprache setzen (beim Start und nach einem Sprachwechsel).</summary>
        private void ApplyTexts()
        {
            SuspendLayout();
            Text = F("Fenstertitel", AppInfo.Name);   // Version steht im „Über“-Dialog
            menu.AccessibleName = T("Menuezeile");
            mnuTheme.Text = DesignTexte.T("Darstellung_Menu");
            mnuSystem.Text = DesignTexte.T("Darstellung_System");
            mnuLight.Text = DesignTexte.T("Darstellung_Hell");
            mnuDark.Text = DesignTexte.T("Darstellung_Dunkel");
            mnuLanguage.TexteSetzen();
            mnuAbout.Text = T("Menu_Ueber");

            header.Subtitle = T("Untertitel");
            header.AccessibleName = F("Fenstertitel", AppInfo.Name);
            header.Invalidate();

            lblListTitle.Text = T("Karte_Fotos");
            btnAdd.Text = T("Knopf_Hinzufuegen");
            btnRemove.Text = T("Knopf_Entfernen");
            btnClear.Text = T("Knopf_Leeren");
            list.Columns[0].Text = T("Spalte_Datei");
            list.Columns[1].Text = T("Spalte_Ordner");
            list.Columns[2].Text = T("Spalte_Status");
            list.AccessibleName = T("Liste_Name");
            list.AccessibleDescription = T("Liste_Info");
            foreach (ListViewItem item in list.Items) ShowStatus(item);
            dropZone.MainText = T("Ablage_Haupt");
            dropZone.SubText = T("Ablage_Unter");
            dropZone.AccessibleName = T("Ablage_Name");
            dropZone.Invalidate();

            lblTarget.Text = T("Feld_Speicherort");
            rbOriginal.Text = T("Wahl_Original");
            rbOther.Text = T("Wahl_Anderer");
            btnTarget.Text = T("Knopf_Durchsuchen");
            btnTarget.AccessibleName = T("Name_Durchsuchen");
            txtTarget.AccessibleName = T("Name_Ausgabeordner");
            lblQuality.Text = T("Feld_Qualitaet");
            cboQuality.AccessibleName = T("Name_Qualitaet");
            RefreshQualityTexts();
            lblOptions.Text = T("Feld_Optionen");
            chkOverwrite.Text = T("Option_Ueberschreiben");

            progress.AccessibleName = T("Name_Fortschritt");
            btnStart.Text = Running ? T("Knopf_Abbrechen") : T("Knopf_Starten");
            UpdateCount();
            lblStatus.Text = statusText();
            ResumeLayout(true);
        }

        /// <summary>Die ComboBox übernimmt neue Texte nur, wenn die Einträge neu gesetzt werden.</summary>
        private void RefreshQualityTexts()
        {
            int index = Math.Max(0, cboQuality.SelectedIndex);
            cboQuality.Items.Clear();
            cboQuality.Items.AddRange(QualityLevels);
            cboQuality.SelectedIndex = index;
            ShowQualityHint();
        }

        private void ShowQualityHint()
        {
            string text = ((QualityLevel)cboQuality.SelectedItem).Hint;
            lblQualityHint.Text = text;
            cboQuality.AccessibleDescription = text;   // Screenreader lesen den Hinweis mit vor
        }

        private void SetStatusText(Func<string> text)
        {
            statusText = text;
            lblStatus.Text = text();
        }

        private void WireEvents()
        {
            mnuLanguage.Geaendert += (s, e) =>
            {
                Settings.SaveLanguage(Sprache.Wahl);
                ApplyTexts();
                ApplyTheme();   // Tooltips der Menüeinträge, neu gezeichnete Elemente
            };

            foreach (Control c in new Control[] { this, list, dropZone, header })
            {
                c.DragEnter += OnDragEnter;
                c.DragDrop += OnDragDrop;
            }
            dropZone.DragLeave += (s, e) => dropZone.IsDragTarget = false;
            dropZone.Activated += (s, e) => ChooseFiles();

            // Liste: Zeilen und Spaltenköpfe werden selbst gezeichnet
            list.DrawColumnHeader += OnDrawColumnHeader;
            list.DrawItem += (s, e) => { };   // alles in DrawSubItem
            list.DrawSubItem += OnDrawSubItem;
            list.Resize += (s, e) => FitLastColumn();
            list.ColumnWidthChanged += (s, e) => { if (e.ColumnIndex < 2) FitLastColumn(); };
            list.ItemSelectionChanged += (s, e) => list.Invalidate(e.Item.Bounds);
            list.GotFocus += (s, e) => list.Invalidate();
            list.LostFocus += (s, e) => list.Invalidate();

            btnAdd.Click += (s, e) => ChooseFiles();
            btnRemove.Click += (s, e) => RemoveSelected();
            list.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Delete) RemoveSelected();
                if (e.Control && e.KeyCode == Keys.A)
                    foreach (ListViewItem i in list.Items) i.Selected = true;
            };

            btnClear.Click += (s, e) =>
            {
                if (Running) return;
                list.Items.Clear();
                known.Clear();
                progress.Value = 0;
                UpdateUi();
            };

            EventHandler toggleTarget = (s, e) =>
            {
                txtTarget.Enabled = rbOther.Checked && !Running;
                btnTarget.Enabled = rbOther.Checked && !Running;
            };
            rbOriginal.CheckedChanged += toggleTarget;
            rbOther.CheckedChanged += toggleTarget;
            txtTarget.EnabledChanged += (s, e) => StyleTargetBox();
            toggleTarget(this, EventArgs.Empty);   // Anfangszustand (Ordner des Originals → gesperrt)

            btnTarget.Click += (s, e) =>
            {
                using (var dlg = new FolderBrowserDialog { Description = T("Dialog_Ausgabeordner") })
                {
                    if (Directory.Exists(txtTarget.Text)) dlg.SelectedPath = txtTarget.Text;
                    if (dlg.ShowDialog(this) == DialogResult.OK) txtTarget.Text = dlg.SelectedPath;
                }
            };

            cboQuality.SelectedIndexChanged += (s, e) =>
            {
                if (cboQuality.SelectedIndex >= 0) ShowQualityHint();
            };

            foreach (ToolStripMenuItem item in new[] { mnuSystem, mnuLight, mnuDark })
            {
                item.Click += (s, e) =>
                {
                    var mode = (ThemeMode)((ToolStripMenuItem)s).Tag;
                    if (mode == themeMode) return;
                    themeMode = mode;
                    Settings.SaveTheme(mode);
                    ApplyTheme();
                };
            }

            // Fenster-Designs (Bildlaufleisten, ComboBox-Pfeil) lassen sich erst setzen, wenn das
            // jeweilige Steuerelement erzeugt ist – das geschieht nach dem Hauptfenster.
            list.HandleCreated += (s, e) => ThemeHelper.SetControlTheme(list.Handle, palette.IsDark);
            cboQuality.HandleCreated += (s, e) => ThemeHelper.SetComboTheme(cboQuality.Handle, palette.IsDark);

            // Umstellungen in Windows (App-Modus, Kontrastdesign) sofort übernehmen
            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;

            btnStart.Click += OnStartClick;
            mnuAbout.Click += (s, e) => ShowAbout();

            // Doppelklick öffnet den Ordner der Datei im Explorer
            list.DoubleClick += (s, e) =>
            {
                if (list.SelectedItems.Count == 0) return;
                var entry = (Entry)list.SelectedItems[0].Tag;
                Process.Start("explorer.exe", $"/select,\"{entry.Path}\"");
            };

            Shown += (s, e) => { if (startPaths.Length > 0) AddPaths(startPaths); };

            FormClosing += (s, e) =>
            {
                if (!Running) return;
                // erst die laufende Umwandlung sauber beenden, dann schließen
                closeWhenDone = true;
                cts.Cancel();
                e.Cancel = true;
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyTheme();   // vor dem ersten Anzeigen, damit nichts hell aufblitzt
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;   // statisches Ereignis
            base.Dispose(disposing);
        }

        // ------------------------------------------------------------------ Darstellung

        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            switch (e.Category)
            {
                case UserPreferenceCategory.General:        // heller/dunkler App-Modus
                case UserPreferenceCategory.VisualStyle:
                case UserPreferenceCategory.Color:          // Kontrastdesign, Systemfarben
                case UserPreferenceCategory.Accessibility:
                    BeginInvoke((Action)ApplyTheme);
                    break;
            }
        }

        private void ApplyTheme()
        {
            palette = ThemeHelper.Resolve(themeMode);
            Palette p = palette;
            SuspendLayout();

            if (IsHandleCreated) ThemeHelper.SetTitleBar(Handle, p.IsDark);
            BackColor = p.Back;
            ForeColor = p.Text;
            root.BackColor = p.Back;

            // Menüzeile; im Windows-Kontrastdesign gelten dessen Farben, die Auswahl ist dann gesperrt
            menu.Renderer = p.IsHighContrast ? (ToolStripRenderer)new ToolStripSystemRenderer() : new ThemedMenuRenderer(p);
            menu.BackColor = p.Back;
            foreach (ToolStripMenuItem item in new[] { mnuSystem, mnuLight, mnuDark })
            {
                item.Checked = (ThemeMode)item.Tag == themeMode;
                item.Enabled = !p.IsHighContrast;
                item.ToolTipText = p.IsHighContrast ? DesignTexte.T("Darstellung_Kontrast") : null;
            }

            header.Palette = p;
            listCard.Palette = p;
            settingsCard.Palette = p;
            dropZone.Palette = p;
            progress.Palette = p;

            // Texte auf den Karten
            foreach (Label l in new[] { lblListTitle, lblTarget, lblQuality, lblOptions })
            {
                l.ForeColor = p.Text;
                l.BackColor = p.Card;
            }
            lblCount.ForeColor = p.SubtleText;
            lblCount.BackColor = p.Card;
            lblQualityHint.ForeColor = p.SubtleText;
            lblQualityHint.BackColor = p.Card;
            lblStatus.ForeColor = p.SubtleText;
            lblStatus.BackColor = p.Back;

            list.BackColor = p.Card;
            list.ForeColor = p.Text;
            if (list.IsHandleCreated) ThemeHelper.SetControlTheme(list.Handle, p.IsDark);

            foreach (Button b in new[] { btnAdd, btnRemove, btnClear, btnTarget, btnStart })
                StyleButton(b, (bool)b.Tag);

            foreach (ButtonBase c in new ButtonBase[] { rbOriginal, rbOther, chkOverwrite })
            {
                c.FlatStyle = p.IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                c.ForeColor = p.Text;
                c.BackColor = p.Card;
            }

            StyleTargetBox();

            cboQuality.BackColor = p.InputBack;
            cboQuality.ForeColor = p.Text;
            if (cboQuality.IsHandleCreated) ThemeHelper.SetComboTheme(cboQuality.Handle, p.IsDark);

            ResumeLayout();
            Invalidate(true);
        }

        /// <summary>Eingabefeld „anderer Ordner“: gesperrt sichtbar gedämpft, sonst wie ein Eingabefeld.</summary>
        private void StyleTargetBox()
        {
            txtTarget.BackColor = txtTarget.Enabled ? palette.InputBack : palette.DisabledBack;
            txtTarget.ForeColor = palette.Text;
        }

        /// <summary>Flache Knöpfe in den Farben der Palette; der Hauptknopf ist mit der Akzentfarbe gefüllt.</summary>
        private void StyleButton(Button b, bool primary)
        {
            Palette p = palette;
            if (p.IsHighContrast)
            {
                b.FlatStyle = FlatStyle.Standard;
                b.UseVisualStyleBackColor = true;
                b.ForeColor = SystemColors.ControlText;
                return;
            }
            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;
            if (primary)
            {
                b.BackColor = b.Enabled ? p.Accent : p.DisabledBack;
                b.ForeColor = p.AccentText;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = p.AccentHover;
                b.FlatAppearance.MouseDownBackColor = p.AccentPressed;
            }
            else
            {
                b.BackColor = b.Enabled ? p.ControlBack : p.DisabledBack;
                b.ForeColor = p.Text;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = p.ControlBorder;
                b.FlatAppearance.MouseOverBackColor = p.ControlHover;
                b.FlatAppearance.MouseDownBackColor = p.ControlBorder;
            }
        }

        private void OnDrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var back = new SolidBrush(palette.ListHeaderBack))
            using (var line = new Pen(palette.CardBorder))
            {
                g.FillRectangle(back, e.Bounds);
                g.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                if (e.ColumnIndex < list.Columns.Count - 1)
                    g.DrawLine(line, e.Bounds.Right - 1, e.Bounds.Top + S(6), e.Bounds.Right - 1, e.Bounds.Bottom - S(6));
            }
            var r = new Rectangle(e.Bounds.X + textPad, e.Bounds.Y, e.Bounds.Width - 2 * textPad, e.Bounds.Height);
            using (var bold = new Font(list.Font, FontStyle.Bold))
                TextRenderer.DrawText(g, e.Header.Text, bold, r, palette.SubtleText,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private void OnDrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            Graphics g = e.Graphics;
            Palette p = palette;
            ListViewItem item = e.Item;
            var entry = (Entry)item.Tag;
            bool selected = item.Selected;

            Color back = selected ? p.Selection : (e.ItemIndex % 2 == 1 ? p.AltRow : p.Card);
            using (var b = new SolidBrush(back)) g.FillRectangle(b, e.Bounds);

            // Auswahl zusätzlich mit Akzentbalken links kennzeichnen (nicht nur über die Farbe)
            if (selected && e.ColumnIndex == 0)
                using (var b = new SolidBrush(p.Accent)) g.FillRectangle(b, e.Bounds.X, e.Bounds.Y + S(4), S(3), e.Bounds.Height - S(8));

            var r = new Rectangle(e.Bounds.X + textPad, e.Bounds.Y, e.Bounds.Width - 2 * textPad, e.Bounds.Height);
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
            Color fore = p.Text;

            switch (e.ColumnIndex)
            {
                case 1:
                    fore = p.SubtleText;
                    flags |= TextFormatFlags.PathEllipsis;
                    break;
                case 2:
                    fore = p.StatusColor(entry.Kind);
                    flags |= TextFormatFlags.EndEllipsis;
                    int dot = S(9);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var b = new SolidBrush(selected && p.IsHighContrast ? p.SelectionText : fore))
                        g.FillEllipse(b, r.X, e.Bounds.Y + (e.Bounds.Height - dot) / 2, dot, dot);
                    r.X += dot + S(8);
                    r.Width -= dot + S(8);
                    break;
                default:
                    flags |= TextFormatFlags.EndEllipsis;
                    break;
            }
            if (selected && p.IsHighContrast) fore = p.SelectionText;
            TextRenderer.DrawText(g, e.SubItem.Text, list.Font, r, fore, flags);

            // Tastaturfokus sichtbar machen
            if (e.ColumnIndex == list.Columns.Count - 1 && item.Focused && list.Focused)
            {
                Rectangle row = item.Bounds;
                row.Inflate(-1, -1);
                ControlPaint.DrawFocusRectangle(g, row, p.Text, back);
            }
        }

        /// <summary>Letzte Spalte füllt die Restbreite, damit rechts kein ungestalteter Kopfbereich bleibt.</summary>
        private void FitLastColumn()
        {
            if (list.Columns.Count < 3) return;
            int rest = list.ClientSize.Width - list.Columns[0].Width - list.Columns[1].Width;
            list.Columns[2].Width = Math.Max(S(160), rest);
        }

        // ------------------------------------------------------------------ Liste

        private void ChooseFiles()
        {
            if (Running) return;
            using (var dlg = new OpenFileDialog
            {
                Title = T("Dialog_Fotos"),
                Filter = $"{T("Filter_Heic")} (*.heic;*.heif)|*.heic;*.heif|{T("Filter_Alle")} (*.*)|*.*",
                Multiselect = true,
            })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) AddPaths(dlg.FileNames);
            }
        }

        private void OnDragEnter(object sender, DragEventArgs e)
        {
            bool ok = !Running && e.Data.GetDataPresent(DataFormats.FileDrop);
            e.Effect = ok ? DragDropEffects.Copy : DragDropEffects.None;
            if (sender == dropZone) dropZone.IsDragTarget = ok;
        }

        private void OnDragDrop(object sender, DragEventArgs e)
        {
            dropZone.IsDragTarget = false;
            if (e.Data.GetData(DataFormats.FileDrop) is string[] paths) AddPaths(paths);
        }

        private static bool IsHeic(string path) =>
            Extensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

        private async void AddPaths(IEnumerable<string> paths)
        {
            if (Running) return;
            UseWaitCursor = true;
            int before = list.Items.Count;
            try
            {
                var input = paths.ToList();
                // Ordner rekursiv im Hintergrund durchsuchen, damit das Fenster nicht einfriert
                List<string> files = await System.Threading.Tasks.Task.Run(() => CollectFiles(input));

                list.BeginUpdate();
                foreach (string f in files)
                {
                    if (!known.Add(f)) continue;   // keine Doppelten
                    var item = new ListViewItem(Path.GetFileName(f)) { Tag = new Entry(f) };
                    item.SubItems.Add(Path.GetDirectoryName(f));
                    item.SubItems.Add("");
                    ShowStatus(item);
                    list.Items.Add(item);
                }
                list.EndUpdate();
            }
            finally
            {
                UseWaitCursor = false;
                UpdateUi();
                int added = list.Items.Count - before;
                SetStatusText(() => added == 1 ? T("Ein_Foto_Hinzu")
                    : added > 0 ? F("Fotos_Hinzu", added)
                    : T("Keine_Fotos"));
            }
        }

        private static List<string> CollectFiles(IEnumerable<string> paths)
        {
            var result = new List<string>();
            foreach (string p in paths)
            {
                if (Directory.Exists(p)) Walk(p, result);
                else if (File.Exists(p) && IsHeic(p)) result.Add(Path.GetFullPath(p));
            }
            return result;
        }

        private static void Walk(string dir, List<string> result)
        {
            // Fehler in einzelnen Ordnern (z. B. keine Berechtigung) überspringen statt abzubrechen
            try { result.AddRange(Directory.EnumerateFiles(dir).Where(IsHeic).OrderBy(f => f, StringComparer.OrdinalIgnoreCase)); }
            catch { }
            try { foreach (string d in Directory.EnumerateDirectories(dir)) Walk(d, result); }
            catch { }
        }

        private void RemoveSelected()
        {
            if (Running) return;
            // gesammelt entfernen: erst danach neu zeichnen
            list.BeginUpdate();
            try
            {
                foreach (ListViewItem item in list.SelectedItems.Cast<ListViewItem>().ToList())
                {
                    known.Remove(((Entry)item.Tag).Path);
                    list.Items.Remove(item);
                }
            }
            finally { list.EndUpdate(); }
            UpdateUi();
        }

        private void SetResult(ListViewItem item, Func<string> text, StatusKind kind)
        {
            var entry = (Entry)item.Tag;
            entry.Kind = kind;
            entry.Status = text;
            ShowStatus(item);
            list.Invalidate(item.Bounds);
        }

        private static void ShowStatus(ListViewItem item)
        {
            string text = ((Entry)item.Tag).Status();
            item.SubItems[2].Text = text;
            item.ToolTipText = text;   // vollständiger Text, falls die Spalte zu schmal ist
        }

        private void UpdateCount()
        {
            int n = list.Items.Count;
            lblCount.Text = n == 0 ? "" : n == 1 ? T("Ein_Foto") : F("Anzahl_Fotos", n);
        }

        private void UpdateUi()
        {
            int n = list.Items.Count;
            bool empty = n == 0;
            dropZone.Visible = empty;
            list.Visible = !empty;
            UpdateCount();
            btnRemove.Enabled = !empty && !Running;
            btnClear.Enabled = !empty && !Running;
            btnStart.Enabled = Running || !empty;
            if (empty && !Running) SetStatusText(() => T("Status_Bereit"));
            if (!empty) FitLastColumn();
        }

        private void SetEditable(bool on)
        {
            foreach (Control c in new Control[] { btnAdd, rbOriginal, rbOther, cboQuality, chkOverwrite })
                c.Enabled = on;
            btnRemove.Enabled = on && list.Items.Count > 0;
            btnClear.Enabled = on && list.Items.Count > 0;
            txtTarget.Enabled = on && rbOther.Checked;
            btnTarget.Enabled = on && rbOther.Checked;
            mnuLanguage.Enabled = on;
            btnStart.Text = on ? T("Knopf_Starten") : T("Knopf_Abbrechen");
            btnStart.Enabled = true;
        }

        // ------------------------------------------------------------------ Umwandlung

        private async void OnStartClick(object sender, EventArgs e)
        {
            if (Running)
            {
                cts.Cancel();
                btnStart.Enabled = false;
                return;
            }

            string targetDir = null;
            if (rbOther.Checked)
            {
                targetDir = txtTarget.Text.Trim();
                if (targetDir.Length == 0 || !Directory.Exists(targetDir))
                {
                    MessageBox.Show(this, T("Meldung_Zielordner"), AppInfo.Name,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var open = list.Items.Cast<ListViewItem>().Where(i => !((Entry)i.Tag).Done).ToList();
            if (open.Count == 0)
            {
                SetStatusText(() => T("Status_AllesFertig"));
                return;
            }

            cts = new CancellationTokenSource();
            SetEditable(false);
            progress.Maximum = open.Count;
            progress.Value = 0;
            int quality = ((QualityLevel)cboQuality.SelectedItem).Value;
            bool overwrite = chkOverwrite.Checked;
            int ok = 0, skipped = 0, failed = 0, i = 0;

            try
            {
                foreach (ListViewItem item in open)
                {
                    if (cts.IsCancellationRequested) break;
                    i++;
                    var entry = (Entry)item.Tag;
                    string dir = targetDir ?? Path.GetDirectoryName(entry.Path);
                    string target = Path.Combine(dir, Path.GetFileNameWithoutExtension(entry.Path) + ".jpg");

                    if (!File.Exists(entry.Path))
                    {
                        SetResult(item, () => T("Fehler_Fehlt"), StatusKind.Error);
                        failed++;
                    }
                    else if (File.Exists(target) && !overwrite)
                    {
                        SetResult(item, () => T("Ergebnis_Uebersprungen"), StatusKind.Skipped);
                        skipped++;
                    }
                    else
                    {
                        SetResult(item, () => T("Ergebnis_Laeuft"), StatusKind.Busy);
                        item.EnsureVisible();
                        int current = i;
                        string name = item.Text;
                        SetStatusText(() => F("Status_Laeuft", current, open.Count, name));
                        try
                        {
                            string error = await converter.ConvertAsync(entry.Path, target, quality, cts.Token);
                            if (error == null)
                            {
                                SetResult(item, () => T("Ergebnis_Fertig"), StatusKind.Ok);
                                ok++;
                            }
                            else
                            {
                                SetResult(item, () => F("Fehler", error), StatusKind.Error);
                                failed++;
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            SetResult(item, () => T("Ergebnis_Abgebrochen"), StatusKind.Canceled);
                        }
                        catch (Exception ex)
                        {
                            string message = ex.Message;
                            SetResult(item, () => F("Fehler", message), StatusKind.Error);
                            failed++;
                        }
                    }
                    progress.Value = i;
                }
            }
            finally
            {
                bool canceled = cts.IsCancellationRequested;
                cts.Dispose();
                cts = null;
                SetEditable(true);
                UpdateUi();
                SetStatusText(() => F(canceled ? "Status_Abgebrochen" : "Status_Fertig", ok, skipped, failed));
                if (closeWhenDone) Close();
            }
        }

        // ------------------------------------------------------------------ Über

        private void ShowAbout()
        {
            string text = F("Ueber_Text", AppInfo.Name, AppInfo.Version, AppInfo.Description, AppInfo.Copyright,
                AppInfo.ImageMagickVersion(converter.MagickPath));
            MessageBox.Show(this, text, F("Ueber_Titel", AppInfo.Name), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
