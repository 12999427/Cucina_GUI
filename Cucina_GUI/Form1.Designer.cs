namespace Cucina_GUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lst_DaFare = new ListBox();
            prg_Attuale = new ProgressBar();
            lst_Completati = new ListBox();
            lst_Logs = new ListBox();
            lbl_Attuale = new Label();
            SuspendLayout();
            // 
            // lst_DaFare
            // 
            lst_DaFare.FormattingEnabled = true;
            lst_DaFare.Location = new Point(280, 180);
            lst_DaFare.Name = "lst_DaFare";
            lst_DaFare.Size = new Size(120, 94);
            lst_DaFare.TabIndex = 0;
            // 
            // prg_Attuale
            // 
            prg_Attuale.Location = new Point(429, 227);
            prg_Attuale.Name = "prg_Attuale";
            prg_Attuale.Size = new Size(200, 23);
            prg_Attuale.TabIndex = 1;
            // 
            // lst_Completati
            // 
            lst_Completati.FormattingEnabled = true;
            lst_Completati.Location = new Point(657, 180);
            lst_Completati.Name = "lst_Completati";
            lst_Completati.Size = new Size(120, 94);
            lst_Completati.TabIndex = 2;
            // 
            // lst_Logs
            // 
            lst_Logs.FormattingEnabled = true;
            lst_Logs.Location = new Point(12, 17);
            lst_Logs.Name = "lst_Logs";
            lst_Logs.Size = new Size(153, 409);
            lst_Logs.TabIndex = 3;
            // 
            // lbl_Attuale
            // 
            lbl_Attuale.Location = new Point(429, 193);
            lbl_Attuale.Name = "lbl_Attuale";
            lbl_Attuale.Size = new Size(200, 23);
            lbl_Attuale.TabIndex = 4;
            lbl_Attuale.Text = "label1";
            lbl_Attuale.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbl_Attuale);
            Controls.Add(lst_Logs);
            Controls.Add(lst_Completati);
            Controls.Add(prg_Attuale);
            Controls.Add(lst_DaFare);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox lst_DaFare;
        private ProgressBar prg_Attuale;
        private ListBox lst_Completati;
        private ListBox lst_Logs;
        private Label lbl_Attuale;
    }
}
