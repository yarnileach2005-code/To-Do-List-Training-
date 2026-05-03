namespace ToDoList;

partial class ToDoList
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        label1 = new System.Windows.Forms.Label();
        textBox2 = new System.Windows.Forms.TextBox();
        title = new System.Windows.Forms.Label();
        titleTextbox = new System.Windows.Forms.TextBox();
        describtionTextbox = new System.Windows.Forms.TextBox();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        newButton = new System.Windows.Forms.Button();
        editButton = new System.Windows.Forms.Button();
        deleteButton = new System.Windows.Forms.Button();
        saveButton = new System.Windows.Forms.Button();
        toDoListView = new System.Windows.Forms.DataGridView();
        ((System.ComponentModel.ISupportInitialize)toDoListView).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(12, 145);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(289, 22);
        label1.TabIndex = 3;
        label1.Visible = false;
        // 
        // textBox2
        // 
        textBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        textBox2.Location = new System.Drawing.Point(12, 170);
        textBox2.Name = "textBox2";
        textBox2.Size = new System.Drawing.Size(1026, 23);
        textBox2.TabIndex = 2;
        textBox2.Visible = false;
        // 
        // title
        // 
        title.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        title.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        title.Location = new System.Drawing.Point(12, 9);
        title.Name = "title";
        title.Size = new System.Drawing.Size(1113, 136);
        title.TabIndex = 0;
        title.Text = "To Do List";
        title.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // titleTextbox
        // 
        titleTextbox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        titleTextbox.Location = new System.Drawing.Point(12, 165);
        titleTextbox.Name = "titleTextbox";
        titleTextbox.Size = new System.Drawing.Size(1113, 23);
        titleTextbox.TabIndex = 1;
        // 
        // describtionTextbox
        // 
        describtionTextbox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        describtionTextbox.Location = new System.Drawing.Point(12, 210);
        describtionTextbox.Name = "describtionTextbox";
        describtionTextbox.Size = new System.Drawing.Size(1113, 23);
        describtionTextbox.TabIndex = 2;
        // 
        // label2
        // 
        label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        label2.Location = new System.Drawing.Point(12, 191);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(1113, 20);
        label2.TabIndex = 3;
        label2.Text = "Describtion:";
        // 
        // label3
        // 
        label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        label3.Location = new System.Drawing.Point(12, 146);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(1113, 20);
        label3.TabIndex = 4;
        label3.Text = "Title:";
        // 
        // newButton
        // 
        newButton.Location = new System.Drawing.Point(12, 239);
        newButton.Name = "newButton";
        newButton.Size = new System.Drawing.Size(274, 30);
        newButton.TabIndex = 5;
        newButton.Text = "New";
        newButton.UseVisualStyleBackColor = true;
        newButton.Click += newButton_Click;
        // 
        // editButton
        // 
        editButton.Location = new System.Drawing.Point(292, 239);
        editButton.Name = "editButton";
        editButton.Size = new System.Drawing.Size(274, 30);
        editButton.TabIndex = 11;
        editButton.Text = "Edit";
        editButton.UseVisualStyleBackColor = true;
        editButton.Click += editButton_Click_1;
        // 
        // deleteButton
        // 
        deleteButton.Location = new System.Drawing.Point(572, 239);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new System.Drawing.Size(274, 30);
        deleteButton.TabIndex = 12;
        deleteButton.Text = "Delete";
        deleteButton.UseVisualStyleBackColor = true;
        deleteButton.Click += deleteButton_Click;
        // 
        // saveButton
        // 
        saveButton.Location = new System.Drawing.Point(851, 239);
        saveButton.Name = "saveButton";
        saveButton.Size = new System.Drawing.Size(274, 30);
        saveButton.TabIndex = 13;
        saveButton.Text = "Save";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += saveButton_Click;
        // 
        // toDoListView
        // 
        toDoListView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        toDoListView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        toDoListView.BackgroundColor = System.Drawing.Color.White;
        toDoListView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        toDoListView.Location = new System.Drawing.Point(12, 275);
        toDoListView.Name = "toDoListView";
        toDoListView.Size = new System.Drawing.Size(1113, 545);
        toDoListView.TabIndex = 14;
        toDoListView.Text = "dataGridView1";
        // 
        // ToDoList
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.Silver;
        ClientSize = new System.Drawing.Size(1137, 832);
        Controls.Add(toDoListView);
        Controls.Add(saveButton);
        Controls.Add(deleteButton);
        Controls.Add(editButton);
        Controls.Add(newButton);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(describtionTextbox);
        Controls.Add(titleTextbox);
        Controls.Add(title);
        Location = new System.Drawing.Point(15, 15);
        Text = "To Do List";
        Load += ToDoList_Load;
        ((System.ComponentModel.ISupportInitialize)toDoListView).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.DataGridView toDoListView;

    private System.Windows.Forms.Button newButton;
    private System.Windows.Forms.Button deleteButton;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button editButton;

    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.TextBox describtionTextbox;
    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.TextBox titleTextbox;

    private System.Windows.Forms.Label title;

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox textBox2;

    #endregion
}