namespace Lab6InWinForms
{
    partial class MenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuForm));
            MainLabel = new Label();
            FirstTaskButton = new Button();
            SecondTaskButton = new Button();
            ThirdTaskButton = new Button();
            AuthorsLabel = new Label();
            FourhTaskButton = new Button();
            FifthTaskButton = new Button();
            SixthTaskButton = new Button();
            SuspendLayout();
            // 
            // MainLabel
            // 
            resources.ApplyResources(MainLabel, "MainLabel");
            MainLabel.Name = "MainLabel";
            // 
            // FirstTaskButton
            // 
            resources.ApplyResources(FirstTaskButton, "FirstTaskButton");
            FirstTaskButton.Name = "FirstTaskButton";
            FirstTaskButton.UseVisualStyleBackColor = true;
            FirstTaskButton.Click += FirstTaskButtonClicked;
            // 
            // SecondTaskButton
            // 
            resources.ApplyResources(SecondTaskButton, "SecondTaskButton");
            SecondTaskButton.Name = "SecondTaskButton";
            SecondTaskButton.UseVisualStyleBackColor = true;
            SecondTaskButton.Click += SecondButtonTaskClicked;
            // 
            // ThirdTaskButton
            // 
            resources.ApplyResources(ThirdTaskButton, "ThirdTaskButton");
            ThirdTaskButton.Name = "ThirdTaskButton";
            ThirdTaskButton.UseVisualStyleBackColor = true;
            ThirdTaskButton.Click += ThirdButtonTaskClicked;
            // 
            // AuthorsLabel
            // 
            resources.ApplyResources(AuthorsLabel, "AuthorsLabel");
            AuthorsLabel.Name = "AuthorsLabel";
            // 
            // FourhTaskButton
            // 
            resources.ApplyResources(FourhTaskButton, "FourhTaskButton");
            FourhTaskButton.Name = "FourhTaskButton";
            FourhTaskButton.UseVisualStyleBackColor = true;
            FourhTaskButton.Click += FourhTaskButtonClicked;
            // 
            // FifthTaskButton
            // 
            resources.ApplyResources(FifthTaskButton, "FifthTaskButton");
            FifthTaskButton.Name = "FifthTaskButton";
            FifthTaskButton.UseVisualStyleBackColor = true;
            FifthTaskButton.Click += FifthTaskButtonClicked;
            // 
            // SixthTaskButton
            // 
            resources.ApplyResources(SixthTaskButton, "SixthTaskButton");
            SixthTaskButton.Name = "SixthTaskButton";
            SixthTaskButton.UseVisualStyleBackColor = true;
            SixthTaskButton.Click += SixthTaskButtonClicked;
            // 
            // MenuForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(SixthTaskButton);
            Controls.Add(FifthTaskButton);
            Controls.Add(FourhTaskButton);
            Controls.Add(AuthorsLabel);
            Controls.Add(ThirdTaskButton);
            Controls.Add(SecondTaskButton);
            Controls.Add(FirstTaskButton);
            Controls.Add(MainLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MenuForm";
            ShowIcon = false;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label MainLabel;
        private Button FirstTaskButton;
        private Button SecondTaskButton;
        private Button ThirdTaskButton;
        private Label AuthorsLabel;
        private Button FourhTaskButton;
        private Button FifthTaskButton;
        private Button SixthTaskButton;
    }
}
