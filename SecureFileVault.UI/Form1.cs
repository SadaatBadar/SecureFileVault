using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SecureFileVault.UI
{
    public partial class Form1 : Form
    {
        [DllImport("CryptoEngine.dll", CharSet = CharSet.Unicode)]
        private static extern int EncryptFileAES(
            string inputPath,
            string outputPath,
            string password);

        [DllImport("CryptoEngine.dll", CharSet = CharSet.Unicode)]
        private static extern int DecryptFileAES(
            string inputPath,
            string outputPath,
            string password);

        TextBox txtFilePath;
        TextBox txtPassword;
        Label lblStatus;

        public Form1()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Secure File Vault";
            this.Width = 500;
            this.Height = 250;

            Label lblFile = new Label { Text = "Selected File:", Left = 10, Top = 20 };
            txtFilePath = new TextBox { Left = 100, Top = 18, Width = 280, ReadOnly = true };
            Button btnBrowse = new Button { Text = "Browse", Left = 390, Top = 16 };

            Label lblPwd = new Label { Text = "Password:", Left = 10, Top = 60 };
            txtPassword = new TextBox
            {
                Left = 100,
                Top = 58,
                Width = 200,
                UseSystemPasswordChar = true
            };

            Button btnEncrypt = new Button { Text = "Encrypt", Left = 100, Top = 100 };
            Button btnDecrypt = new Button { Text = "Decrypt", Left = 200, Top = 100 };

            lblStatus = new Label { Text = "Status: Idle", Left = 10, Top = 150, AutoSize = true };

            btnBrowse.Click += BtnBrowse_Click;
            btnEncrypt.Click += BtnEncrypt_Click;
            btnDecrypt.Click += BtnDecrypt_Click;

            this.Controls.AddRange(new Control[]
            {
                lblFile, txtFilePath, btnBrowse,
                lblPwd, txtPassword,
                btnEncrypt, btnDecrypt,
                lblStatus
            });
        }

        private void BtnBrowse_Click(object? sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
                txtFilePath.Text = dlg.FileName;
        }

        private void BtnEncrypt_Click(object? sender, EventArgs e)
        {
            string input = txtFilePath.Text;
            string output = input + ".enc";

            int result = EncryptFileAES(input, output, txtPassword.Text);

            lblStatus.Text = result == 0
                ? "Status: Encryption successful"
                : "Status: Encryption failed";
        }

        private void BtnDecrypt_Click(object? sender, EventArgs e)
        {
            string input = txtFilePath.Text;

            if (!input.EndsWith(".enc"))
            {
                MessageBox.Show("Select a .enc file");
                return;
            }

            string output = input.Substring(0, input.Length - 4);

            int result = DecryptFileAES(input, output, txtPassword.Text);

            lblStatus.Text = result == 0
                ? "Status: Decryption successful"
                : "Status: Decryption failed";
        }
    }
}
