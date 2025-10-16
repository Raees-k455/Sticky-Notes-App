using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using StickyNotesApp.Models;
using StickyNotesApp.Services;


namespace StickyNotesApp
{
    public partial class MainBrowserForm : Form
    {
        private DatabaseService dbService;
        private List<Note> currentNotes;
        private ListBox notesListBox;
        private TextBox searchTextBox;
        private Button newNoteButton;
        private Button deleteButton;
        private Button openButton;

        public MainBrowserForm()
        {
            InitializeComponent();
            dbService = new DatabaseService();
            LoadNotes();
        }

        private void InitializeComponent()
        {
            // Form setup
            this.Text = "Sticky Notes Browser";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Title label
            Label titleLabel = new Label();
            titleLabel.Text = "My Sticky Notes";
            titleLabel.Font = new Font("Arial", 18, FontStyle.Bold);
            titleLabel.Location = new Point(20, 20);
            titleLabel.AutoSize = true;
            this.Controls.Add(titleLabel);

            // Search box
            searchTextBox = new TextBox();
            searchTextBox.Location = new Point(20, 70);
            searchTextBox.Size = new Size(300, 25);
            searchTextBox.PlaceholderText = "Search notes...";
            searchTextBox.TextChanged += SearchTextBox_TextChanged;
            this.Controls.Add(searchTextBox);

            // New Note button
            newNoteButton = new Button();
            newNoteButton.Text = "➕ New Note";
            newNoteButton.Location = new Point(330, 68);
            newNoteButton.Size = new Size(100, 25);
            newNoteButton.Click += NewNoteButton_Click;
            this.Controls.Add(newNoteButton);

            // Notes list box
            notesListBox = new ListBox();
            notesListBox.Location = new Point(20, 110);
            notesListBox.Size = new Size(410, 300);
            notesListBox.Font = new Font("Arial", 10);
            notesListBox.SelectedIndexChanged += NotesListBox_SelectedIndexChanged;
            this.Controls.Add(notesListBox);

            // Open button
            openButton = new Button();
            openButton.Text = "Open";
            openButton.Location = new Point(450, 110);
            openButton.Size = new Size(100, 30);
            openButton.Enabled = false;
            openButton.Click += OpenButton_Click;
            this.Controls.Add(openButton);

            // Delete button
            deleteButton = new Button();
            deleteButton.Text = "Delete";
            deleteButton.Location = new Point(450, 150);
            deleteButton.Size = new Size(100, 30);
            deleteButton.Enabled = false;
            deleteButton.Click += DeleteButton_Click;
            this.Controls.Add(deleteButton);

            // Status label
            Label statusLabel = new Label();
            statusLabel.Text = "Double-click a note to open it";
            statusLabel.Location = new Point(20, 420);
            statusLabel.AutoSize = true;
            statusLabel.ForeColor = Color.Gray;
            this.Controls.Add(statusLabel);
        }

        private void LoadNotes()
        {
            currentNotes = dbService.GetAllNotes();
            UpdateNotesList();
        }

        private void UpdateNotesList()
        {
            notesListBox.Items.Clear();
            
            foreach (var note in currentNotes)
            {
                string displayText = $"{note.Title} - {note.ModifiedDate:MM/dd/yyyy}";
                if (string.IsNullOrEmpty(note.Title))
                {
                    displayText = $"(Untitled) - {note.ModifiedDate:MM/dd/yyyy}";
                }
                notesListBox.Items.Add(displayText);
            }

            // Update status
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = notesListBox.SelectedIndex >= 0;
            openButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(searchTextBox.Text))
            {
                LoadNotes();
            }
            else
            {
                currentNotes = dbService.SearchNotes(searchTextBox.Text);
                UpdateNotesList();
            }
        }

        private void NotesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void NewNoteButton_Click(object sender, EventArgs e)
        {
            // Create a new note and open it in editor
            var newNote = new Note();
            newNote.Title = "New Note";
            OpenNoteInEditor(newNote);
        }

        private void OpenButton_Click(object sender, EventArgs e)
        {
            if (notesListBox.SelectedIndex >= 0)
            {
                OpenSelectedNote();
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (notesListBox.SelectedIndex >= 0 && currentNotes.Count > 0)
            {
                var selectedNote = currentNotes[notesListBox.SelectedIndex];
                var result = MessageBox.Show($"Delete '{selectedNote.Title}'?", "Confirm Delete", 
                                           MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    dbService.DeleteNote(selectedNote.ID);
                    LoadNotes(); // Refresh the list
                }
            }
        }

        private void OpenSelectedNote()
        {
            if (notesListBox.SelectedIndex >= 0 && currentNotes.Count > 0)
            {
                var selectedNote = currentNotes[notesListBox.SelectedIndex];
                OpenNoteInEditor(selectedNote);
            }
        }
private void OpenNoteInEditor(Note note)
{
    var stickyNoteForm = new StickyNoteForm(note);
    stickyNoteForm.Show();
}

        // Double-click to open note
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            notesListBox.DoubleClick += (s, args) => OpenSelectedNote();
        }
    }
}