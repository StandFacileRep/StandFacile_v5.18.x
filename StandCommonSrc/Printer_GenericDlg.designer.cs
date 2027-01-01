namespace StandFacile
{
    partial class GenPrinterDlg
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.GP_labelEmptyInitial = new System.Windows.Forms.Label();
            this.GP_labelEmptyFinal = new System.Windows.Forms.Label();
            this.GP_numUpDown_RigheIniziali = new System.Windows.Forms.NumericUpDown();
            this.GP_numUpDown_RigheFinali = new System.Windows.Forms.NumericUpDown();
            this.GP_checkBox_CassaInlineNumero = new System.Windows.Forms.CheckBox();
            this.GP_checkBox_CenterTableAndName = new System.Windows.Forms.CheckBox();
            this.GP_checkBox_CopertiNelleCopie = new System.Windows.Forms.CheckBox();
            this.GP_checkBox_LogoNelleCopie = new System.Windows.Forms.CheckBox();
            this.GP_checkBox_StarsOnUnderGroup = new System.Windows.Forms.CheckBox();
            this.GP_ckBoxLocalSettings = new System.Windows.Forms.CheckBox();
            this.GP_checkBox_ShowUnitPriceOnReceipt = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.GP_numUpDown_RigheIniziali)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GP_numUpDown_RigheFinali)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Image = global::StandFacile.Properties.Resources.Cancel;
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.Location = new System.Drawing.Point(144, 269);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(81, 28);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Annulla";
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.Image = global::StandFacile.Properties.Resources.OK;
            this.btnOK.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOK.Location = new System.Drawing.Point(290, 269);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(72, 28);
            this.btnOK.TabIndex = 15;
            this.btnOK.Text = "OK";
            this.btnOK.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.BtnOK_Click);
            // 
            // GP_labelEmptyInitial
            // 
            this.GP_labelEmptyInitial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_labelEmptyInitial.AutoSize = true;
            this.GP_labelEmptyInitial.Font = new System.Drawing.Font("Tahoma", 9F);
            this.GP_labelEmptyInitial.Location = new System.Drawing.Point(319, 184);
            this.GP_labelEmptyInitial.Name = "GP_labelEmptyInitial";
            this.GP_labelEmptyInitial.Size = new System.Drawing.Size(109, 14);
            this.GP_labelEmptyInitial.TabIndex = 82;
            this.GP_labelEmptyInitial.Text = "Righe vuote iniziali:";
            // 
            // GP_labelEmptyFinal
            // 
            this.GP_labelEmptyFinal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_labelEmptyFinal.AutoSize = true;
            this.GP_labelEmptyFinal.Font = new System.Drawing.Font("Tahoma", 9F);
            this.GP_labelEmptyFinal.Location = new System.Drawing.Point(319, 230);
            this.GP_labelEmptyFinal.Name = "GP_labelEmptyFinal";
            this.GP_labelEmptyFinal.Size = new System.Drawing.Size(104, 14);
            this.GP_labelEmptyFinal.TabIndex = 83;
            this.GP_labelEmptyFinal.Text = "Righe vuote finali:";
            // 
            // GP_numUpDown_RigheIniziali
            // 
            this.GP_numUpDown_RigheIniziali.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_numUpDown_RigheIniziali.Location = new System.Drawing.Point(442, 182);
            this.GP_numUpDown_RigheIniziali.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.GP_numUpDown_RigheIniziali.Name = "GP_numUpDown_RigheIniziali";
            this.GP_numUpDown_RigheIniziali.Size = new System.Drawing.Size(45, 20);
            this.GP_numUpDown_RigheIniziali.TabIndex = 84;
            this.GP_numUpDown_RigheIniziali.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.GP_numUpDown_RigheIniziali.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // GP_numUpDown_RigheFinali
            // 
            this.GP_numUpDown_RigheFinali.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_numUpDown_RigheFinali.Location = new System.Drawing.Point(442, 228);
            this.GP_numUpDown_RigheFinali.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.GP_numUpDown_RigheFinali.Name = "GP_numUpDown_RigheFinali";
            this.GP_numUpDown_RigheFinali.Size = new System.Drawing.Size(45, 20);
            this.GP_numUpDown_RigheFinali.TabIndex = 85;
            this.GP_numUpDown_RigheFinali.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.GP_numUpDown_RigheFinali.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // GP_checkBox_CassaInlineNumero
            // 
            this.GP_checkBox_CassaInlineNumero.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_checkBox_CassaInlineNumero.AutoSize = true;
            this.GP_checkBox_CassaInlineNumero.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GP_checkBox_CassaInlineNumero.Location = new System.Drawing.Point(19, 180);
            this.GP_checkBox_CassaInlineNumero.Name = "GP_checkBox_CassaInlineNumero";
            this.GP_checkBox_CassaInlineNumero.Size = new System.Drawing.Size(194, 18);
            this.GP_checkBox_CassaInlineNumero.TabIndex = 87;
            this.GP_checkBox_CassaInlineNumero.Text = "Cassa inline con numero ordine";
            // 
            // GP_checkBox_CenterTableAndName
            // 
            this.GP_checkBox_CenterTableAndName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_checkBox_CenterTableAndName.AutoSize = true;
            this.GP_checkBox_CenterTableAndName.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GP_checkBox_CenterTableAndName.Location = new System.Drawing.Point(320, 84);
            this.GP_checkBox_CenterTableAndName.Name = "GP_checkBox_CenterTableAndName";
            this.GP_checkBox_CenterTableAndName.Size = new System.Drawing.Size(149, 18);
            this.GP_checkBox_CenterTableAndName.TabIndex = 89;
            this.GP_checkBox_CenterTableAndName.Text = "Centra Tavolo e Nome";
            // 
            // GP_checkBox_CopertiNelleCopie
            // 
            this.GP_checkBox_CopertiNelleCopie.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_checkBox_CopertiNelleCopie.AutoSize = true;
            this.GP_checkBox_CopertiNelleCopie.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GP_checkBox_CopertiNelleCopie.Location = new System.Drawing.Point(19, 84);
            this.GP_checkBox_CopertiNelleCopie.Name = "GP_checkBox_CopertiNelleCopie";
            this.GP_checkBox_CopertiNelleCopie.Size = new System.Drawing.Size(205, 18);
            this.GP_checkBox_CopertiNelleCopie.TabIndex = 92;
            this.GP_checkBox_CopertiNelleCopie.Text = "stampa i coperti in tutte le copie";
            this.GP_checkBox_CopertiNelleCopie.UseVisualStyleBackColor = true;
            // 
            // GP_checkBox_LogoNelleCopie
            // 
            this.GP_checkBox_LogoNelleCopie.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_checkBox_LogoNelleCopie.AutoSize = true;
            this.GP_checkBox_LogoNelleCopie.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GP_checkBox_LogoNelleCopie.Location = new System.Drawing.Point(19, 132);
            this.GP_checkBox_LogoNelleCopie.Name = "GP_checkBox_LogoNelleCopie";
            this.GP_checkBox_LogoNelleCopie.Size = new System.Drawing.Size(203, 18);
            this.GP_checkBox_LogoNelleCopie.TabIndex = 91;
            this.GP_checkBox_LogoNelleCopie.Text = "stampa il Logo anche nelle copie";
            this.GP_checkBox_LogoNelleCopie.UseVisualStyleBackColor = true;
            // 
            // GP_checkBox_StarsOnUnderGroup
            // 
            this.GP_checkBox_StarsOnUnderGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_checkBox_StarsOnUnderGroup.AutoSize = true;
            this.GP_checkBox_StarsOnUnderGroup.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GP_checkBox_StarsOnUnderGroup.Location = new System.Drawing.Point(320, 134);
            this.GP_checkBox_StarsOnUnderGroup.Name = "GP_checkBox_StarsOnUnderGroup";
            this.GP_checkBox_StarsOnUnderGroup.Size = new System.Drawing.Size(186, 18);
            this.GP_checkBox_StarsOnUnderGroup.TabIndex = 93;
            this.GP_checkBox_StarsOnUnderGroup.Text = "evidenzia le categorie con \'#\'";
            // 
            // GP_ckBoxLocalSettings
            // 
            this.GP_ckBoxLocalSettings.AutoSize = true;
            this.GP_ckBoxLocalSettings.Font = new System.Drawing.Font("Tahoma", 9F);
            this.GP_ckBoxLocalSettings.Location = new System.Drawing.Point(19, 32);
            this.GP_ckBoxLocalSettings.Name = "GP_ckBoxLocalSettings";
            this.GP_ckBoxLocalSettings.Size = new System.Drawing.Size(357, 18);
            this.GP_ckBoxLocalSettings.TabIndex = 94;
            this.GP_ckBoxLocalSettings.Text = "memorizza localmente (o vengono prese tramite il DataBase)";
            this.GP_ckBoxLocalSettings.UseVisualStyleBackColor = true;
            this.GP_ckBoxLocalSettings.CheckedChanged += new System.EventHandler(this.CheckBoxLocalSettings_CheckedChanged);
            // 
            // GP_checkBox_ShowUnitPriceOnReceipt
            // 
            this.GP_checkBox_ShowUnitPriceOnReceipt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GP_checkBox_ShowUnitPriceOnReceipt.AutoSize = true;
            this.GP_checkBox_ShowUnitPriceOnReceipt.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GP_checkBox_ShowUnitPriceOnReceipt.Location = new System.Drawing.Point(19, 228);
            this.GP_checkBox_ShowUnitPriceOnReceipt.Name = "GP_checkBox_ShowUnitPriceOnReceipt";
            this.GP_checkBox_ShowUnitPriceOnReceipt.Size = new System.Drawing.Size(229, 18);
            this.GP_checkBox_ShowUnitPriceOnReceipt.TabIndex = 95;
            this.GP_checkBox_ShowUnitPriceOnReceipt.Text = "mostra prezzo unitario nello scontrino";
            // 
            // GenPrinterDlg
            // 
            this.AcceptButton = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(515, 313);
            this.Controls.Add(this.GP_checkBox_ShowUnitPriceOnReceipt);
            this.Controls.Add(this.GP_ckBoxLocalSettings);
            this.Controls.Add(this.GP_checkBox_StarsOnUnderGroup);
            this.Controls.Add(this.GP_checkBox_CopertiNelleCopie);
            this.Controls.Add(this.GP_checkBox_LogoNelleCopie);
            this.Controls.Add(this.GP_checkBox_CenterTableAndName);
            this.Controls.Add(this.GP_numUpDown_RigheFinali);
            this.Controls.Add(this.GP_numUpDown_RigheIniziali);
            this.Controls.Add(this.GP_labelEmptyFinal);
            this.Controls.Add(this.GP_labelEmptyInitial);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.GP_checkBox_CassaInlineNumero);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GenPrinterDlg";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Impostazioni Generiche di stampa";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GenPrinterDlg_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.GP_numUpDown_RigheIniziali)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GP_numUpDown_RigheFinali)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label GP_labelEmptyInitial;
        private System.Windows.Forms.Label GP_labelEmptyFinal;
        private System.Windows.Forms.NumericUpDown GP_numUpDown_RigheIniziali;
        private System.Windows.Forms.NumericUpDown GP_numUpDown_RigheFinali;
        private System.Windows.Forms.CheckBox GP_checkBox_CassaInlineNumero;
        private System.Windows.Forms.CheckBox GP_checkBox_CenterTableAndName;
        private System.Windows.Forms.CheckBox GP_checkBox_CopertiNelleCopie;
        private System.Windows.Forms.CheckBox GP_checkBox_LogoNelleCopie;
        private System.Windows.Forms.CheckBox GP_checkBox_StarsOnUnderGroup;
        private System.Windows.Forms.CheckBox GP_ckBoxLocalSettings;
        private System.Windows.Forms.CheckBox GP_checkBox_ShowUnitPriceOnReceipt;
    }
}