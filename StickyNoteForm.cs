using System;
using System.Drawing;
using System.Windows.Forms;
using StickyNotesApp.Models;
using StickyNotesApp.Services;

namespace StickyNotesApp
{
    public partial class StickyNoteForm : Form
    {
        private Note currentNote;
        private DatabaseService dbService;
        private bool isNewNote = false;
        
        private TextBox titleTextBox;
        private TextBox contentTextBox;
        private Button closeButton;
        private Button saveButton;
        private Button deleteButton;

        public StickyNoteForm(Note note)
        {
            currentNote = note;
            dbService = new DatabaseService();
            isNewNote = note.ID == 0;
            
            InitializeComponent();
            LoadNoteData();
        }

        private void InitializeComponent()
        {
            // Form properties for sticky note look
            this.Text = "Sticky Note";
            this.Size = new Size(400, 500);
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
            this.TopMost = true; // Always on top!
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightYellow;
            
            // Set position if note has saved position
            if (currentNote.PositionX > 0 && currentNote.PositionY > 0)
            {
                this.Location = new Point(currentNote.PositionX, currentNote.PositionY);
                this.Size = new Size(currentNote.Width, currentNote.Height);
            }

            // Title textbox
            titleTextBox = new TextBox();
            titleTextBox.Location = new Point(10, 10);
            titleTextBox.Size = new Size(this.Width - 80, 25);
            titleTextBox.Font = new Font("Arial", 11, FontStyle.Bold);
            titleTextBox.BorderStyle = BorderStyle.None;
            titleTextBox.BackColor = Color.LightYellow;
            titleTextBox.PlaceholderText = "Note Title...";
            titleTextBox.TextChanged += TitleTextBox_TextChanged;
            this.Controls.Add(titleTextBox);

            // Close button (X)
            closeButton = new Button();
            closeButton.Text = "X";
            closeButton.Size = new Size(25, 25);
            closeButton.Location = new Point(this.Width - 35, 10);
            closeButton.BackColor = Color.Red;
            closeButton.ForeColor = Color.White;
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.Click += (s, e) => this.Close();
            this.Controls.Add(closeButton);

            // Save button (✓)
            saveButton = new Button();
            saveButton.Text = "✓";
            saveButton.Size = new Size(25, 25);
            saveButton.Location = new Point(this.Width - 65, 10);
            saveButton.BackColor = Color.Green;
            saveButton.ForeColor = Color.White;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Click += SaveButton_Click;
            this.Controls.Add(saveButton);

            // Content textbox
            contentTextBox = new TextBox();
            contentTextBox.Multiline = true;
            contentTextBox.Location = new Point(10, 45);
            contentTextBox.Size = new Size(this.Width - 25, this.Height - 80);
            contentTextBox.Font = new Font("Arial", 10);
            contentTextBox.BorderStyle = BorderStyle.None;
            contentTextBox.BackColor = Color.LightYellow;
            contentTextBox.ScrollBars = ScrollBars.Vertical;
            contentTextBox.AcceptsTab = true;
            contentTextBox.TextChanged += ContentTextBox_TextChanged;
            this.Controls.Add(contentTextBox);

            // Delete button (for existing notes)
            if (!isNewNote)
            {
                deleteButton = new Button();
                deleteButton.Text = "🗑️";
                deleteButton.Size = new Size(25, 25);
                deleteButton.Location = new Point(this.Width - 95, 10);
                deleteButton.BackColor = Color.Orange;
                deleteButton.ForeColor = Color.White;
                deleteButton.FlatStyle = FlatStyle.Flat;
                deleteButton.Click += DeleteButton_Click;
                this.Controls.Add(deleteButton);
            }

            // Handle form resize
            this.Resize += StickyNoteForm_Resize;
        }

        private void LoadNoteData()
        {
            titleTextBox.Text = currentNote.Title;
            contentTextBox.Text = currentNote.Content;
            UpdateFormTitle();
        }

        private void UpdateFormTitle()
        {
            string title = string.IsNullOrEmpty(titleTextBox.Text) ? "Untitled Note" : titleTextBox.Text;
            this.Text = title.Length > 20 ? title.Substring(0, 20) + "..." : title;
        }

       private void TitleTextBox_TextChanged(object sender, EventArgs e)
{
    // Just update the note title, don't change form title automatically
    currentNote.Title = titleTextBox.Text;
    AutoSave();
}

        private void ContentTextBox_TextChanged(object sender, EventArgs e)
        {
            currentNote.Content = contentTextBox.Text;
            AutoSave();
        }

       private void AutoSave()
{
    // Save position and size
    currentNote.PositionX = this.Location.X;
    currentNote.PositionY = this.Location.Y;
    currentNote.Width = this.Width;
    currentNote.Height = this.Height;

    // Auto-save after a short delay - explicitly use Forms Timer
    System.Windows.Forms.Timer autoSaveTimer = new System.Windows.Forms.Timer();
    autoSaveTimer.Interval = 1000; // 1 second delay
    autoSaveTimer.Tick += (s, e) =>
    {
        dbService.SaveNote(currentNote);
        autoSaveTimer.Stop();
        autoSaveTimer.Dispose();
    };
    autoSaveTimer.Start();
}

        private void SaveButton_Click(object sender, EventArgs e)
        {
            dbService.SaveNote(currentNote);
            // Update form title only when explicitly saved
            UpdateFormTitle();
            MessageBox.Show("Note saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Delete this note?", "Confirm Delete", 
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                dbService.DeleteNote(currentNote.ID);
                this.Close();
            }
        }

        private void StickyNoteForm_Resize(object sender, EventArgs e)
        {
            // Adjust controls when form is resized
            titleTextBox.Width = this.Width - 80;
            contentTextBox.Width = this.Width - 25;
            contentTextBox.Height = this.Height - 80;
            
            // Reposition buttons
            closeButton.Location = new Point(this.Width - 35, 10);
            saveButton.Location = new Point(this.Width - 65, 10);
            if (deleteButton != null)
                deleteButton.Location = new Point(this.Width - 95, 10);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Auto-save when closing
            if (!string.IsNullOrEmpty(titleTextBox.Text) || !string.IsNullOrEmpty(contentTextBox.Text))
            {
                dbService.SaveNote(currentNote);
            }
            base.OnFormClosing(e);
        }
    }
}