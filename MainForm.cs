using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExcelUnlocker
{
    internal class MainForm : Form
    {
        // ── Controles ─────────────────────────────────────────────────────────
        private ToolStrip                toolStrip;
        private StatusStrip              statusStrip;
        private ToolStripStatusLabel     lblStatus;
        private ToolStripStatusLabel     lblStatusRight;
        private ToolStripProgressBar     tspProgress;
        private ToolStripDropDownButton  tsbLang;
        private ToolStripButton          tsbOpen;
        private ToolStripButton          tsbUnlock;
        private ToolStripButton          tsbClear;
        private ToolStripButton          tsbEncrypted;
        private ToolStripButton          tsbLicense;
        private ImageList                imgList;

        private ListView  listView;
        private Panel     pnlOptions;
        private CheckBox  cbOverwrite;
        private CheckBox  cbVba;

        // ── Índices en el ImageList ───────────────────────────────────────────
        const int IMG_OPEN      = 0;
        const int IMG_UNLOCK    = 1;
        const int IMG_CLEAR     = 2;
        const int IMG_LANG      = 3;
        const int IMG_FILE      = 4;
        const int IMG_OK        = 5;
        const int IMG_ERR       = 6;
        const int IMG_MICROSOFT = 7;
        const int IMG_LICENSE   = 8;

        // ── Estado ────────────────────────────────────────────────────────────
        private bool   _running;
        private bool   _vbaWarned;
        private string _filePath = string.Empty;

        internal MainForm()
        {
            BuildUI();
            LicenseManager.Load();
            LicenseManager.VerifyOnline();
            ApplyLanguage();
            AllowDrop = true;
            DragEnter += OnDragEnter;
            DragDrop  += OnDragDrop;
        }

        internal static Image GetImageFromList(int index)
        {
            // Usado por LicenseForm para obtener imagen del ImageList
            var tmp = new ImageList { ImageSize = new Size(16, 16), ColorDepth = ColorDepth.Depth32Bit };
            tmp.Images.Add(LoadPng("icon_open"));
            tmp.Images.Add(LoadPng("icon_unlock"));
            tmp.Images.Add(LoadPng("icon_clear"));
            tmp.Images.Add(LoadPng("icon_lang"));
            tmp.Images.Add(LoadPng("icon_file"));
            tmp.Images.Add(LoadPng("icon_ok"));
            tmp.Images.Add(LoadPng("icon_error"));
            return index < tmp.Images.Count ? tmp.Images[index] : null;
        }

        // ── Build UI ──────────────────────────────────────────────────────────
        private void BuildUI()
        {
            Text            = "Excel Unlocker";
            ClientSize      = new Size(640, 460);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox     = false;
            MinimumSize     = new Size(580, 400);
            Font            = new Font("Tahoma", 8.25f);
            using (var s = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("ExcelUnlocker.resource.Excel.ico"))
                if (s != null) Icon = new Icon(s);

            // ── ImageList con iconos del sistema ──────────────────────────────
            imgList = new ImageList { ImageSize = new Size(16, 16), ColorDepth = ColorDepth.Depth32Bit };
            imgList.Images.Add(LoadPng("icon_open"));      // 0 Open
            imgList.Images.Add(LoadPng("icon_unlock"));    // 1 Unlock
            imgList.Images.Add(LoadPng("icon_clear"));     // 2 Clear
            imgList.Images.Add(LoadPng("icon_lang"));      // 3 Lang
            imgList.Images.Add(LoadPng("icon_file"));      // 4 File en lista
            imgList.Images.Add(LoadPng("icon_ok"));        // 5 OK
            imgList.Images.Add(LoadPng("icon_error"));     // 6 Error
            imgList.Images.Add(LoadPng("icon_microsoft")); // 7 Encrypted?
            imgList.Images.Add(LoadPng("icon_license"));   // 8 License

            // ── Toolbar ───────────────────────────────────────────────────────
            toolStrip = new ToolStrip
            {
                ImageList  = imgList,
                Font       = new Font("Tahoma", 8.25f),
                GripStyle  = ToolStripGripStyle.Hidden,
                ImageScalingSize = new Size(16, 16)
            };

            tsbOpen = new ToolStripButton
            {
                ImageIndex   = IMG_OPEN,
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                TextImageRelation = TextImageRelation.ImageBeforeText
            };
            tsbOpen.Click += (s, e) => BrowseFile();

            tsbUnlock = new ToolStripButton
            {
                ImageIndex   = IMG_UNLOCK,
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                TextImageRelation = TextImageRelation.ImageBeforeText
            };
            tsbUnlock.Click += BtnUnlock_Click;

            tsbClear = new ToolStripButton
            {
                ImageIndex   = IMG_CLEAR,
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                TextImageRelation = TextImageRelation.ImageBeforeText
            };
            tsbClear.Click += (s, e) => ClearList();

            tsbLicense = new ToolStripButton
            {
                ImageIndex        = IMG_LICENSE,
                DisplayStyle      = ToolStripItemDisplayStyle.ImageAndText,
                TextImageRelation = TextImageRelation.ImageBeforeText
            };
            tsbLicense.Click += (s, e) =>
            {
                using var form = new LicenseForm();
                form.ShowDialog(this);
                ApplyLanguage();
            };

            tsbEncrypted = new ToolStripButton
            {
                ImageIndex        = IMG_MICROSOFT,
                DisplayStyle      = ToolStripItemDisplayStyle.ImageAndText,
                TextImageRelation = TextImageRelation.ImageBeforeText
            };
            tsbEncrypted.Click += (s, e) =>
                System.Diagnostics.Process.Start("https://support.microsoft.com/es-es/office/proteger-un-archivo-de-excel-7359d4ae-7213-4ac2-b058-f75e9311b599");

            // Dropdown de idioma — fácil de extender
            tsbLang = new ToolStripDropDownButton
            {
                ImageIndex   = IMG_LANG,
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                TextImageRelation = TextImageRelation.ImageBeforeText
            };
            // Agregar idiomas al dropdown
            AddLanguageItem(Lang.Language.EN, "English");
            AddLanguageItem(Lang.Language.ES, "Español");
            // Para agregar más idiomas en el futuro: AddLanguageItem(Lang.Language.XX, "Nombre")

            toolStrip.Items.AddRange(new ToolStripItem[]
            {
                tsbOpen,
                new ToolStripSeparator(),
                tsbUnlock,
                new ToolStripSeparator(),
                tsbClear,
                new ToolStripSeparator(),
                tsbLang,
                new ToolStripSeparator(),
                tsbEncrypted,
                new ToolStripSeparator(),
                tsbLicense
            });

            // ── ListView ──────────────────────────────────────────────────────
            listView = new ListView
            {
                Dock          = DockStyle.Fill,
                View          = View.Details,
                FullRowSelect = true,
                GridLines     = true,
                MultiSelect   = true,
                AllowDrop     = true,
                SmallImageList = imgList,
                Font          = new Font("Tahoma", 8.25f),
                BorderStyle   = BorderStyle.Fixed3D
            };
            listView.Columns.Add("", 220);  // Nombre
            listView.Columns.Add("", 90);   // Tipo
            listView.Columns.Add("", 80);   // Tamaño
            listView.Columns.Add("", 130);  // Estado
            listView.Columns.Add("", 0);    // Path (oculto)

            listView.DragEnter += OnDragEnter;
            listView.DragDrop  += OnDragDrop;
            listView.AllowDrop  = true;
            listView.KeyDown   += (s, e) => { if (e.KeyCode == Keys.Delete) RemoveSelected(); };

            // ── Panel opciones ────────────────────────────────────────────────
            pnlOptions = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 52,
                BackColor = SystemColors.Control
            };
            pnlOptions.Paint += (s, e) =>
                e.Graphics.DrawLine(SystemPens.ControlDark, 0, 0, pnlOptions.Width, 0);

            cbOverwrite = new CheckBox { AutoSize = true, Location = new Point(8, 8),  Font = new Font("Tahoma", 8.25f) };
            cbVba       = new CheckBox { AutoSize = true, Location = new Point(8, 30), Font = new Font("Tahoma", 8.25f), Enabled = false };
            cbVba.CheckedChanged += CbVba_CheckedChanged;
            pnlOptions.Controls.AddRange(new Control[] { cbOverwrite, cbVba });

            // ── Status bar ────────────────────────────────────────────────────
            statusStrip = new StatusStrip { Font = new Font("Tahoma", 8.25f), SizingGrip = true };
            lblStatus      = new ToolStripStatusLabel { Spring = false, TextAlign = ContentAlignment.MiddleLeft };
            tspProgress    = new ToolStripProgressBar { Size = new Size(160, 16), Visible = false };
            lblStatusRight = new ToolStripStatusLabel { Spring = true,  TextAlign = ContentAlignment.MiddleRight };
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, tspProgress, lblStatusRight });

            // ── Layout ────────────────────────────────────────────────────────
            Controls.AddRange(new Control[] { listView, pnlOptions, toolStrip, statusStrip });
        }

        // Agrega un item de idioma al dropdown — extensible
        private void AddLanguageItem(Lang.Language lang, string label)
        {
            var item = new ToolStripMenuItem(label);
            item.Click += (s, e) => { Lang.Set(lang); ApplyLanguage(); };
            tsbLang.DropDownItems.Add(item);
        }

        // ── Aplicar idioma ────────────────────────────────────────────────────
        private void ApplyLanguage()
        {
            Text = Lang.AppTitle;

            // Toolbar
            tsbOpen.Text        = Lang.TbOpen;
            tsbOpen.ToolTipText = Lang.TbOpen;
            tsbUnlock.Text        = Lang.TbUnlock;
            tsbUnlock.ToolTipText = Lang.TbUnlock;
            tsbClear.Text        = Lang.TbClear;
            tsbClear.ToolTipText = Lang.TbClear;
            tsbLang.Text              = Lang.TbLang;
            tsbLang.ToolTipText       = Lang.TbLang;
            tsbEncrypted.Text         = Lang.TbEncrypted;
            tsbEncrypted.ToolTipText  = Lang.TbEncrypted;
            tsbLicense.Text           = Lang.TbLicense;
            tsbLicense.ToolTipText    = Lang.TbLicense;
            tsbLicense.ImageIndex     = LicenseManager.IsPro ? IMG_OK : IMG_LICENSE;
            tsbLicense.ForeColor      = LicenseManager.IsPro ? Color.DarkGreen : SystemColors.ControlText;

            // Columnas
            listView.Columns[0].Text = Lang.ColName;
            listView.Columns[1].Text = Lang.ColType;
            listView.Columns[2].Text = Lang.ColSize;
            listView.Columns[3].Text = Lang.ColStatus;

            // Opciones
            cbOverwrite.Text = Lang.Overwrite;
            cbVba.Text       = Lang.UnlockVba;

            // Status
            lblStatusRight.Text = Lang.FooterDev + "   v1.1.0";
            lblStatus.Text = listView.Items.Count == 0
                ? Lang.StatusReady
                : string.Format(Lang.StatusFile, listView.Items.Count);

            // Marcar idioma activo en el dropdown
            foreach (ToolStripMenuItem mi in tsbLang.DropDownItems)
                mi.Checked = mi.Text == (Lang.Current == Lang.Language.EN ? "English" : "Español");

            // Re-etiquetas en la lista
            foreach (ListViewItem it in listView.Items)
            {
                string ext = Path.GetExtension(it.SubItems[4].Text).ToLowerInvariant().TrimStart('.');
                it.SubItems[1].Text = ext.ToUpperInvariant() + " " + Lang.WordFile;
            }
        }

        // ── Drag & Drop ───────────────────────────────────────────────────────
        private void OnDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }
        private void OnDragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            foreach (var f in files) LoadFile(f);
        }

        // ── Browse / Load / Clear ─────────────────────────────────────────────
        private void BrowseFile()
        {
            if (_running) return;
            string startDir = string.IsNullOrEmpty(_filePath) ? "C:\\" :
                Path.GetDirectoryName(_filePath) ?? "C:\\";

            using var dlg = new OpenFileDialog
            {
                Title            = Lang.DlgTitle,
                Filter           = Lang.DlgFilter,
                InitialDirectory = startDir,
                Multiselect      = true,
                RestoreDirectory = true
            };
            if (dlg.ShowDialog() == DialogResult.OK)
                foreach (var f in dlg.FileNames) LoadFile(f);
        }

        private void LoadFile(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext != ".xlsx" && ext != ".xlsm" && ext != ".xlam") return;

            foreach (ListViewItem ex in listView.Items)
                if (ex.SubItems[4].Text == path) return;

            var fi   = new FileInfo(path);
            string size = fi.Exists ? FormatSize(fi.Length) : "-";
            string type = ext.ToUpperInvariant().TrimStart('.') + " " + Lang.WordFile;

            var item = new ListViewItem(fi.Name, IMG_FILE);
            item.SubItems.Add(type);
            item.SubItems.Add(size);
            item.SubItems.Add(Lang.StatusReady);
            item.SubItems.Add(path);
            listView.Items.Add(item);

            _filePath = path;
            RefreshVbaCheckbox();
            lblStatus.Text = string.Format(Lang.StatusFile, listView.Items.Count);
        }

        private void ClearList()
        {
            if (_running) return;
            listView.Items.Clear();
            _filePath = string.Empty;
            tspProgress.Visible = false;
            cbVba.Enabled = false;
            cbVba.Checked = false;
            lblStatus.Text = Lang.StatusReady;
        }

        private void RemoveSelected()
        {
            if (_running) return;
            foreach (ListViewItem it in listView.SelectedItems) it.Remove();
            RefreshVbaCheckbox();
            lblStatus.Text = listView.Items.Count == 0
                ? Lang.StatusReady
                : string.Format(Lang.StatusFile, listView.Items.Count);
        }

        private void RefreshVbaCheckbox()
        {
            cbVba.Enabled = AnyMacroInList();
            if (!cbVba.Enabled) cbVba.Checked = false;
        }

        private bool AnyMacroInList()
        {
            foreach (ListViewItem it in listView.Items)
            {
                string e = Path.GetExtension(it.SubItems[4].Text).ToLowerInvariant();
                if (e == ".xlsm" || e == ".xlam") return true;
            }
            return false;
        }

        // ── Unlock ────────────────────────────────────────────────────────────
        private async void BtnUnlock_Click(object sender, EventArgs e)
        {
            if (_running) return;
            if (listView.Items.Count == 0)
            {
                MessageBox.Show(Lang.DlgNoFile, Lang.DlgNoFileTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listView.Items.Count > 1 && !LicenseManager.IsPro)
            {
                MessageBox.Show(Lang.ProMultiFile, Lang.ProTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _running = true;
            SetControls(false);
            tspProgress.Visible = true;
            tspProgress.Minimum = 0;
            tspProgress.Maximum = listView.Items.Count * 100;
            tspProgress.Value   = 0;

            bool overwrite = cbOverwrite.Checked;
            bool unlockVba = cbVba.Checked;
            int  done      = 0;

            foreach (ListViewItem item in listView.Items)
            {
                string path = item.SubItems[4].Text;
                item.SubItems[3].Text = Lang.StatusWorking;
                item.ForeColor = SystemColors.GrayText;
                item.ImageIndex = IMG_FILE;
                lblStatus.Text  = string.Format(Lang.StatusProcessing, Path.GetFileName(path));

                int localDone = done;
                var progress  = new Progress<int>(v =>
                    tspProgress.Value = Math.Min(localDone + v, tspProgress.Maximum));

                var result = await Task.Run(() =>
                    Unlocker.Run(path, overwrite, unlockVba, progress));

                done += 100;

                if (result == Unlocker.Result.OK)
                {
                    item.SubItems[3].Text = Lang.StatusDone;
                    item.ForeColor  = Color.DarkGreen;
                    item.ImageIndex = IMG_OK;
                }
                else
                {
                    item.SubItems[3].Text = ResultToString(result);
                    item.ForeColor  = Color.DarkRed;
                    item.ImageIndex = IMG_ERR;
                }
            }

            tspProgress.Value = tspProgress.Maximum;
            lblStatus.Text    = string.Format(Lang.StatusDoneAll, listView.Items.Count);
            SetControls(true);
            _running = false;
        }

        private void CbVba_CheckedChanged(object sender, EventArgs e)
        {
            if (cbVba.Checked && !_vbaWarned)
            {
                _vbaWarned = true;
                MessageBox.Show(Lang.VbaWarning, Lang.VbaWarningTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private void SetControls(bool enabled)
        {
            tsbOpen.Enabled     = enabled;
            tsbUnlock.Enabled   = enabled;
            tsbClear.Enabled    = enabled;
            tsbLang.Enabled     = enabled;
            cbOverwrite.Enabled = enabled;
            cbVba.Enabled       = enabled && AnyMacroInList();
        }

        private string ResultToString(Unlocker.Result r)
        {
            if (r == Unlocker.Result.ErrorWrite) return Lang.ErrWrite;
            if (r == Unlocker.Result.ErrorVba)   return Lang.ErrVba;
            if (r == Unlocker.Result.ErrorZip)   return Lang.ErrZip;
            return Lang.ErrUnknown;
        }

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024)        return bytes + " B";
            if (bytes < 1048576)     return (bytes / 1024) + " KB";
            return (bytes / 1048576) + " MB";
        }

        private static Bitmap LoadPng(string name)
        {
            try
            {
                var stream = Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("ExcelUnlocker.resource." + name + ".png");
                if (stream == null) return new Bitmap(16, 16);
                return new Bitmap(stream);
            }
            catch { return new Bitmap(16, 16); }
        }

    }
}
