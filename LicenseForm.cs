using System;
using System.Drawing;
using System.Windows.Forms;

namespace ExcelUnlocker
{
    internal class LicenseForm : Form
    {
        private Label      lblTitle;
        private Label      lblStatus;
        private Label      lblKey;
        private TextBox    txtKey;
        private Button     btnActivate;
        private Button     btnDeactivate;
        private PictureBox picStatus;

        internal LicenseForm()
        {
            BuildUI();
            RefreshStatus();
        }

        private void BuildUI()
        {
            Text            = Lang.LicFormTitle;
            ClientSize      = new Size(460, 310);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            StartPosition   = FormStartPosition.CenterParent;
            Font            = new Font("Tahoma", 8.25f);

            using (var s = System.Reflection.Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("ExcelUnlocker.resource.Excel.ico"))
                if (s != null) Icon = new System.Drawing.Icon(s);

            // Título
            lblTitle = new Label
            {
                Text      = "Excel Unlocker",
                Font      = new Font("Tahoma", 11f, FontStyle.Bold),
                Location  = new Point(16, 14),
                AutoSize  = true
            };

            // Icono de estado
            picStatus = new PictureBox
            {
                Size     = new Size(16, 16),
                Location = new Point(16, 50),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            // Estado
            lblStatus = new Label
            {
                Location  = new Point(38, 50),
                AutoSize  = true,
                Font      = new Font("Tahoma", 8.25f, FontStyle.Bold)
            };

            // Separador
            var sep = new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Location    = new Point(16, 75),
                Size        = new Size(428, 2)
            };

            // Sección Pro
            var lblProTitle = new Label
            {
                Text      = Lang.LicProTitle,
                Font      = new Font("Tahoma", 8.25f, FontStyle.Bold),
                Location  = new Point(16, 86),
                AutoSize  = true,
                ForeColor = Color.DarkGoldenrod
            };

            var lblProFeature1 = new Label
            {
                Text      = Lang.LicProFeature1,
                Location  = new Point(24, 106),
                AutoSize  = true
            };

            var lblProFeature2 = new Label
            {
                Text      = Lang.LicProFeature2,
                Location  = new Point(24, 122),
                AutoSize  = true
            };

            // Separador 2
            var sep2 = new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Location    = new Point(16, 148),
                Size        = new Size(428, 2)
            };

            // Label clave
            lblKey = new Label
            {
                Text     = Lang.LicKeyLabel,
                Location = new Point(16, 158),
                AutoSize = true
            };

            // TextBox clave
            txtKey = new TextBox
            {
                Location        = new Point(16, 176),
                Size            = new Size(428, 22),
                Font            = new Font("Courier New", 9f),
                CharacterCasing = CharacterCasing.Upper
            };

            // Botón Activar
            btnActivate = new Button
            {
                Text     = Lang.LicBtnActivate,
                Location = new Point(16, 216),
                Size     = new Size(120, 30)
            };
            btnActivate.Click += BtnActivate_Click;

            // Botón Desactivar
            btnDeactivate = new Button
            {
                Text      = Lang.LicBtnDeactivate,
                Location  = new Point(16, 216),
                Size      = new Size(120, 30),
                ForeColor = Color.DarkRed
            };
            btnDeactivate.Click += BtnDeactivate_Click;

            Controls.AddRange(new Control[]
            {
                lblTitle, picStatus, lblStatus, sep,
                lblProTitle, lblProFeature1, lblProFeature2, sep2,
                lblKey, txtKey, btnActivate, btnDeactivate
            });

            AcceptButton = btnActivate;
        }

        private void RefreshStatus()
        {
            if (LicenseManager.IsPro)
            {
                lblStatus.Text        = LicenseManager.StatusText;
                lblStatus.ForeColor   = Color.DarkGreen;
                picStatus.Image       = MainForm.GetImageFromList(5); // IMG_OK
                txtKey.Text           = LicenseManager.LicenseKey;
                txtKey.Enabled        = false;
                btnActivate.Visible   = false;
                btnDeactivate.Visible = true;
            }
            else
            {
                lblStatus.Text        = Lang.LicFree;
                lblStatus.ForeColor   = SystemColors.GrayText;
                picStatus.Image       = null;
                txtKey.Text           = "";
                txtKey.Enabled        = true;
                btnActivate.Visible   = true;
                btnDeactivate.Visible = false;
            }
        }

        private void BtnActivate_Click(object sender, EventArgs e)
        {
            string key = txtKey.Text.Trim();
            btnActivate.Enabled = false;
            btnActivate.Text    = Lang.LicActivating;

            var (ok, msg) = LicenseManager.Activate(key);

            btnActivate.Enabled = true;
            btnActivate.Text    = Lang.LicBtnActivate;

            if (ok)
            {
                MessageBox.Show(msg, Lang.LicFormTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshStatus();
            }
            else
            {
                MessageBox.Show(msg, Lang.LicFormTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeactivate_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(Lang.LicDeactivateConfirm, Lang.LicFormTitle,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            LicenseManager.Deactivate();
            RefreshStatus();
        }
    }
}
