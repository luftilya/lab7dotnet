namespace lab7
{
    partial class FormOf1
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
            components = new System.ComponentModel.Container();
            history_label = new Label();
            find_button = new Button();
            listBox = new ListBox();
            find_label = new Label();
            add_button = new Button();
            del_button = new Button();
            contextMenuStrip = new ContextMenuStrip(components);
            add_ToolStripMenuItem = new ToolStripMenuItem();
            change_ToolStripMenuItem = new ToolStripMenuItem();
            del_ToolStripMenuItem = new ToolStripMenuItem();
            help_label = new Label();
            contextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // history_label
            // 
            history_label.AutoSize = true;
            history_label.Font = new Font("Segoe UI Black", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            history_label.Location = new Point(214, 9);
            history_label.Name = "history_label";
            history_label.Size = new Size(816, 100);
            history_label.TabIndex = 0;
            history_label.Text = "Найти кол-во строк, у которых среднее \r\nарифметическое элементов меньше нуля";
            history_label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // find_button
            // 
            find_button.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            find_button.Location = new Point(80, 242);
            find_button.Name = "find_button";
            find_button.Size = new Size(286, 63);
            find_button.TabIndex = 1;
            find_button.Text = "Найти!";
            find_button.UseVisualStyleBackColor = true;
            find_button.Click += find_button_Click;
            // 
            // listBox
            // 
            listBox.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            listBox.FormattingEnabled = true;
            listBox.Location = new Point(805, 190);
            listBox.Name = "listBox";
            listBox.Size = new Size(413, 250);
            listBox.TabIndex = 3;
            listBox.MouseDown += listBox_MouseDown;
            // 
            // find_label
            // 
            find_label.AutoSize = true;
            find_label.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            find_label.Location = new Point(66, 349);
            find_label.MinimumSize = new Size(300, 54);
            find_label.Name = "find_label";
            find_label.Size = new Size(300, 54);
            find_label.TabIndex = 2;
            find_label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // add_button
            // 
            add_button.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            add_button.Location = new Point(590, 215);
            add_button.Name = "add_button";
            add_button.Size = new Size(183, 90);
            add_button.TabIndex = 4;
            add_button.Text = "добавить\r\nстроку";
            add_button.UseVisualStyleBackColor = true;
            add_button.Click += add_button_Click;
            // 
            // del_button
            // 
            del_button.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            del_button.Location = new Point(590, 324);
            del_button.Name = "del_button";
            del_button.Size = new Size(183, 90);
            del_button.TabIndex = 5;
            del_button.Text = "удалить\r\nстроку";
            del_button.UseVisualStyleBackColor = true;
            del_button.Click += del_button_Click;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.ImageScalingSize = new Size(20, 20);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { add_ToolStripMenuItem, change_ToolStripMenuItem, del_ToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(209, 76);
            // 
            // add_ToolStripMenuItem
            // 
            add_ToolStripMenuItem.Name = "add_ToolStripMenuItem";
            add_ToolStripMenuItem.Size = new Size(208, 24);
            add_ToolStripMenuItem.Text = "Добавить элемент";
            add_ToolStripMenuItem.Click += add_ToolStripMenuItem_Click;
            // 
            // change_ToolStripMenuItem
            // 
            change_ToolStripMenuItem.Name = "change_ToolStripMenuItem";
            change_ToolStripMenuItem.Size = new Size(208, 24);
            change_ToolStripMenuItem.Text = "Изменить элемент";
            change_ToolStripMenuItem.Click += change_ToolStripMenuItem_Click;
            // 
            // del_ToolStripMenuItem
            // 
            del_ToolStripMenuItem.Name = "del_ToolStripMenuItem";
            del_ToolStripMenuItem.Size = new Size(208, 24);
            del_ToolStripMenuItem.Text = "Удалить элемент";
            del_ToolStripMenuItem.Click += del_ToolStripMenuItem_Click;
            // 
            // help_label
            // 
            help_label.AutoSize = true;
            help_label.Font = new Font("Segoe UI", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 204);
            help_label.Location = new Point(148, 136);
            help_label.Name = "help_label";
            help_label.Size = new Size(922, 38);
            help_label.TabIndex = 6;
            help_label.Text = "Для работы со строками нажмите правой кнопкой мыши по строке";
            // 
            // FormOf1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1243, 467);
            Controls.Add(help_label);
            Controls.Add(del_button);
            Controls.Add(add_button);
            Controls.Add(listBox);
            Controls.Add(find_label);
            Controls.Add(find_button);
            Controls.Add(history_label);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormOf1";
            Text = "Количество строк, у которых среднее арифметическое элементов меньше нуля";
            contextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label history_label;
        private Button find_button;
        private Label help_label;
        private ListBox listBox;
        private Label find_label;
        private Button add_button;
        private Button del_button;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem перейтиВОкноСтрокиToolStripMenuItem;
        private ToolStripMenuItem add_ToolStripMenuItem;
        private ToolStripMenuItem change_ToolStripMenuItem;
        private ToolStripMenuItem del_ToolStripMenuItem;
        //private Label help_label;
    }
}