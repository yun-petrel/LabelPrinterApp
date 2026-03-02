using System;
using System.Drawing;
using System.Windows.Forms;

namespace LabelPrinterApp.Dialogs
{
    public partial class InputDialog : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string InputText { get; set; } = string.Empty;
        
        public InputDialog(string title, string prompt)
        {
            InitializeComponent();
            this.Text = title;
            if (lblPrompt != null)
                lblPrompt.Text = prompt;
        }
        
        private void InitializeComponent()
        {
            this.lblPrompt = new Label();
            this.txtInput = new TextBox();
            this.btnOK = new Button();
            this.btnCancel = new Button();
            this.SuspendLayout();
            
            // lblPrompt
            this.lblPrompt = new Label();
            this.lblPrompt.AutoSize = true;
            this.lblPrompt.Location = new Point(12, 20);
            this.lblPrompt.Name = "lblPrompt";
            this.lblPrompt.Size = new Size(200, 15);
            this.lblPrompt.TabIndex = 0;
            
            // txtInput
            this.txtInput = new TextBox();
            this.txtInput.Location = new Point(12, 45);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new Size(260, 23);
            this.txtInput.TabIndex = 1;
            
            // btnOK
            this.btnOK = new Button();
            this.btnOK.DialogResult = DialogResult.OK;
            this.btnOK.Location = new Point(116, 80);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new Size(75, 25);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "确定";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += BtnOK_Click;
            
            // btnCancel
            this.btnCancel = new Button();
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.Location = new Point(197, 80);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(75, 25);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            
            // InputDialog
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new Size(284, 117);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.lblPrompt);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        
        private void BtnOK_Click(object? sender, EventArgs e)
        {
            InputText = txtInput?.Text ?? string.Empty;
        }
        
        private Label? lblPrompt;
        private TextBox? txtInput;
        private Button? btnOK;
        private Button? btnCancel;
    }
}