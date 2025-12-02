namespace Kursova
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.gridView = new System.Windows.Forms.DataGridView();
            this.questionTextBox = new System.Windows.Forms.RichTextBox();
            this.answerTextBox = new System.Windows.Forms.TextBox();
            this.questionsListBox = new System.Windows.Forms.ListBox();
            this.questionsGroupBox = new System.Windows.Forms.GroupBox();
            this.questionNumberLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.checkButton = new System.Windows.Forms.Button();
            this.prevButton = new System.Windows.Forms.Button();
            this.nextButton = new System.Windows.Forms.Button();
            this.showHintButton = new System.Windows.Forms.Button();
            this.solveButton = new System.Windows.Forms.Button();
            this.newGameButton = new System.Windows.Forms.Button();
            this.pointsLabel = new System.Windows.Forms.Label();
            this.menuButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            this.questionsGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridView
            // 
            this.gridView.AllowUserToAddRows = false;
            this.gridView.AllowUserToDeleteRows = false;
            this.gridView.AllowUserToResizeColumns = false;
            this.gridView.AllowUserToResizeRows = false;
            this.gridView.BackgroundColor = System.Drawing.Color.White;
            this.gridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.gridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridView.ColumnHeadersVisible = false;
            this.gridView.Location = new System.Drawing.Point(20, 21);
            this.gridView.MultiSelect = false;
            this.gridView.Name = "gridView";
            this.gridView.ReadOnly = true;
            this.gridView.RowHeadersVisible = false;
            this.gridView.RowHeadersWidth = 51;
            this.gridView.RowTemplate.Height = 24;
            this.gridView.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.gridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.gridView.Size = new System.Drawing.Size(400, 425);
            this.gridView.TabIndex = 0;
            // 
            // questionTextBox
            // 
            this.questionTextBox.BackColor = System.Drawing.Color.White;
            this.questionTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.questionTextBox.Font = new System.Drawing.Font("Arial", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.questionTextBox.Location = new System.Drawing.Point(450, 21);
            this.questionTextBox.Name = "questionTextBox";
            this.questionTextBox.ReadOnly = true;
            this.questionTextBox.Size = new System.Drawing.Size(400, 85);
            this.questionTextBox.TabIndex = 1;
            this.questionTextBox.Text = "";
            // 
            // answerTextBox
            // 
            this.answerTextBox.BackColor = System.Drawing.Color.White;
            this.answerTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.answerTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.answerTextBox.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.answerTextBox.Location = new System.Drawing.Point(450, 117);
            this.answerTextBox.MaxLength = 50;
            this.answerTextBox.Name = "answerTextBox";
            this.answerTextBox.Size = new System.Drawing.Size(250, 30);
            this.answerTextBox.TabIndex = 2;
            // 
            // questionsListBox
            // 
            this.questionsListBox.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.questionsListBox.FormattingEnabled = true;
            this.questionsListBox.ItemHeight = 17;
            this.questionsListBox.Location = new System.Drawing.Point(10, 21);
            this.questionsListBox.Name = "questionsListBox";
            this.questionsListBox.Size = new System.Drawing.Size(380, 174);
            this.questionsListBox.TabIndex = 3;
            // 
            // questionsGroupBox
            // 
            this.questionsGroupBox.BackColor = System.Drawing.Color.White;
            this.questionsGroupBox.Controls.Add(this.questionsListBox);
            this.questionsGroupBox.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.questionsGroupBox.Location = new System.Drawing.Point(450, 212);
            this.questionsGroupBox.Name = "questionsGroupBox";
            this.questionsGroupBox.Size = new System.Drawing.Size(400, 212);
            this.questionsGroupBox.TabIndex = 4;
            this.questionsGroupBox.TabStop = false;
            this.questionsGroupBox.Text = "Все вопросы";
            // 
            // questionNumberLabel
            // 
            this.questionNumberLabel.AutoSize = true;
            this.questionNumberLabel.BackColor = System.Drawing.Color.LightGray;
            this.questionNumberLabel.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.questionNumberLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.questionNumberLabel.Location = new System.Drawing.Point(450, 360);
            this.questionNumberLabel.Name = "questionNumberLabel";
            this.questionNumberLabel.Size = new System.Drawing.Size(130, 19);
            this.questionNumberLabel.TabIndex = 5;
            this.questionNumberLabel.Text = "Вопрос 1 из 10";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusLabel.ForeColor = System.Drawing.Color.DarkGreen;
            this.statusLabel.Location = new System.Drawing.Point(450, 410);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(107, 19);
            this.statusLabel.TabIndex = 6;
            this.statusLabel.Text = "Готов к игре!";
            // 
            // checkButton
            // 
            this.checkButton.BackColor = System.Drawing.Color.LightGreen;
            this.checkButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkButton.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkButton.Location = new System.Drawing.Point(710, 117);
            this.checkButton.Name = "checkButton";
            this.checkButton.Size = new System.Drawing.Size(99, 32);
            this.checkButton.TabIndex = 7;
            this.checkButton.Text = "Проверить";
            this.checkButton.UseVisualStyleBackColor = false;
            this.checkButton.Click += new System.EventHandler(this.checkButton_Click);
            // 
            // prevButton
            // 
            this.prevButton.BackColor = System.Drawing.Color.LightBlue;
            this.prevButton.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.prevButton.Location = new System.Drawing.Point(450, 450);
            this.prevButton.Name = "prevButton";
            this.prevButton.Size = new System.Drawing.Size(100, 37);
            this.prevButton.TabIndex = 8;
            this.prevButton.Text = "Назад";
            this.prevButton.UseVisualStyleBackColor = false;
            this.prevButton.Click += new System.EventHandler(this.prevButton_Click);
            // 
            // nextButton
            // 
            this.nextButton.BackColor = System.Drawing.Color.LightBlue;
            this.nextButton.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.nextButton.Location = new System.Drawing.Point(560, 450);
            this.nextButton.Name = "nextButton";
            this.nextButton.Size = new System.Drawing.Size(100, 37);
            this.nextButton.TabIndex = 9;
            this.nextButton.Text = "Вперед";
            this.nextButton.UseVisualStyleBackColor = false;
            this.nextButton.Click += new System.EventHandler(this.nextButton_Click);
            // 
            // showHintButton
            // 
            this.showHintButton.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.showHintButton.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.showHintButton.Location = new System.Drawing.Point(670, 450);
            this.showHintButton.Name = "showHintButton";
            this.showHintButton.Size = new System.Drawing.Size(102, 37);
            this.showHintButton.TabIndex = 10;
            this.showHintButton.Text = "Подсказка";
            this.showHintButton.UseVisualStyleBackColor = false;
            this.showHintButton.Click += new System.EventHandler(this.showHintButton_Click);
            // 
            // solveButton
            // 
            this.solveButton.BackColor = System.Drawing.Color.Violet;
            this.solveButton.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.solveButton.Location = new System.Drawing.Point(450, 500);
            this.solveButton.Name = "solveButton";
            this.solveButton.Size = new System.Drawing.Size(120, 37);
            this.solveButton.TabIndex = 11;
            this.solveButton.Text = "Решить всё";
            this.solveButton.UseVisualStyleBackColor = false;
            this.solveButton.Click += new System.EventHandler(this.solveButton_Click);
            // 
            // newGameButton
            // 
            this.newGameButton.BackColor = System.Drawing.Color.LightSeaGreen;
            this.newGameButton.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.newGameButton.Location = new System.Drawing.Point(580, 500);
            this.newGameButton.Name = "newGameButton";
            this.newGameButton.Size = new System.Drawing.Size(120, 37);
            this.newGameButton.TabIndex = 12;
            this.newGameButton.Text = "Новая игра";
            this.newGameButton.UseVisualStyleBackColor = false;
            this.newGameButton.Click += new System.EventHandler(this.newGameButton_Click);
            // 
            // pointsLabel
            // 
            this.pointsLabel.AutoSize = true;
            this.pointsLabel.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.pointsLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.pointsLabel.Location = new System.Drawing.Point(450, 385);
            this.pointsLabel.Name = "pointsLabel";
            this.pointsLabel.Size = new System.Drawing.Size(71, 19);
            this.pointsLabel.TabIndex = 13;
            this.pointsLabel.Text = "Очки: 0";
            // 
            // menuButton
            // 
            this.menuButton.BackColor = System.Drawing.Color.LightSkyBlue;
            this.menuButton.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.menuButton.Location = new System.Drawing.Point(710, 500);
            this.menuButton.Name = "menuButton";
            this.menuButton.Size = new System.Drawing.Size(100, 35);
            this.menuButton.TabIndex = 14;
            this.menuButton.Text = "В меню";
            this.menuButton.UseVisualStyleBackColor = false;
            this.menuButton.Click += new System.EventHandler(this.menuButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(882, 603);
            this.Controls.Add(this.menuButton);
            this.Controls.Add(this.pointsLabel);
            this.Controls.Add(this.newGameButton);
            this.Controls.Add(this.questionNumberLabel);
            this.Controls.Add(this.solveButton);
            this.Controls.Add(this.showHintButton);
            this.Controls.Add(this.nextButton);
            this.Controls.Add(this.prevButton);
            this.Controls.Add(this.checkButton);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.questionsGroupBox);
            this.Controls.Add(this.answerTextBox);
            this.Controls.Add(this.questionTextBox);
            this.Controls.Add(this.gridView);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Сканворд - Игра";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            this.questionsGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridView;
        private System.Windows.Forms.RichTextBox questionTextBox;
        private System.Windows.Forms.TextBox answerTextBox;
        private System.Windows.Forms.ListBox questionsListBox;
        private System.Windows.Forms.GroupBox questionsGroupBox;
        private System.Windows.Forms.Label questionNumberLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button checkButton;
        private System.Windows.Forms.Button prevButton;
        private System.Windows.Forms.Button nextButton;
        private System.Windows.Forms.Button showHintButton;
        private System.Windows.Forms.Button solveButton;
        private System.Windows.Forms.Button newGameButton;
        private System.Windows.Forms.Label pointsLabel;
        private System.Windows.Forms.Button menuButton;
    }
}

