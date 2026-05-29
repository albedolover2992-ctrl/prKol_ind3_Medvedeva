namespace ind_3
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
            WordFind = new TextBox();
            Find = new Button();
            Res = new Label();
            Text = new RichTextBox();
            SuspendLayout();
            // 
            // WordFind
            // 
            WordFind.Font = new Font("Times New Roman", 14.25F);
            WordFind.Location = new Point(527, 177);
            WordFind.Name = "WordFind";
            WordFind.Size = new Size(261, 29);
            WordFind.TabIndex = 1;
            // 
            // Find
            // 
            Find.Font = new Font("Times New Roman", 14.25F);
            Find.Location = new Point(527, 212);
            Find.Name = "Find";
            Find.Size = new Size(261, 31);
            Find.TabIndex = 2;
            Find.Text = "Найти";
            Find.UseVisualStyleBackColor = true;
            Find.Click += Find_Click;
            // 
            // Res
            // 
            Res.AutoSize = true;
            Res.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Res.Location = new Point(527, 12);
            Res.Name = "Res";
            Res.Size = new Size(0, 21);
            Res.TabIndex = 3;
            // 
            // Text
            // 
            Text.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Text.Location = new Point(12, 12);
            Text.Name = "Text";
            Text.ReadOnly = true;
            Text.Size = new Size(509, 426);
            Text.TabIndex = 4;
            Text.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Text);
            Controls.Add(Res);
            Controls.Add(Find);
            Controls.Add(WordFind);
            Name = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox WordFind;
        private Button Find;
        private Label Res;
        private RichTextBox Text;
    }
}
