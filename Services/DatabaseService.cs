using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using StickyNotesApp.Models;

namespace StickyNotesApp.Services
{
    public class DatabaseService
    {
        private string connectionString;

        public DatabaseService()
        {
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }
            
            string dbPath = Path.Combine(dataDir, "StickyNotes.db");
            connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Notes (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT,
                        Content TEXT,
                        CreatedDate TEXT,
                        ModifiedDate TEXT,
                        Color TEXT,
                        PositionX INTEGER,
                        PositionY INTEGER,
                        Width INTEGER,
                        Height INTEGER,
                        IsPinned INTEGER,
                        Category TEXT
                    )";
                command.ExecuteNonQuery();
            }
        }

public List<Note> GetAllNotes()
{
    var notes = new List<Note>();
    
    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Notes ORDER BY ModifiedDate DESC";
        
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                notes.Add(new Note
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Title = reader["Title"]?.ToString() ?? "",
                    Content = reader["Content"]?.ToString() ?? "",
                    CreatedDate = DateTime.Parse(reader["CreatedDate"]?.ToString() ?? DateTime.Now.ToString()),
                    ModifiedDate = DateTime.Parse(reader["ModifiedDate"]?.ToString() ?? DateTime.Now.ToString()),
                    Color = reader["Color"]?.ToString() ?? "LightYellow",
                    PositionX = Convert.ToInt32(reader["PositionX"]),
                    PositionY = Convert.ToInt32(reader["PositionY"]),
                    Width = Convert.ToInt32(reader["Width"]),
                    Height = Convert.ToInt32(reader["Height"]),
                    IsPinned = Convert.ToInt32(reader["IsPinned"]) == 1,
                    Category = reader["Category"]?.ToString() ?? "General"
                });
            }
        }
    }
    return notes;
}

        public int SaveNote(Note note)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                
                if (note.ID == 0) // New note
                {
                    var command = connection.CreateCommand();
                    command.CommandText = @"
                        INSERT INTO Notes (Title, Content, CreatedDate, ModifiedDate, Color, PositionX, PositionY, Width, Height, IsPinned, Category)
                        VALUES (@Title, @Content, @CreatedDate, @ModifiedDate, @Color, @PositionX, @PositionY, @Width, @Height, @IsPinned, @Category);
                        SELECT last_insert_rowid();";
                    
                    AddNoteParameters(command, note);
                    note.ID = Convert.ToInt32(command.ExecuteScalar());
                }
                else // Update existing note
                {
                    var command = connection.CreateCommand();
                    command.CommandText = @"
                        UPDATE Notes SET 
                            Title = @Title, 
                            Content = @Content, 
                            ModifiedDate = @ModifiedDate, 
                            Color = @Color, 
                            PositionX = @PositionX, 
                            PositionY = @PositionY, 
                            Width = @Width, 
                            Height = @Height, 
                            IsPinned = @IsPinned, 
                            Category = @Category 
                        WHERE ID = @ID";
                    
                    command.Parameters.AddWithValue("@ID", note.ID);
                    AddNoteParameters(command, note);
                    command.ExecuteNonQuery();
                }
                
                return note.ID;
            }
        }

        public bool DeleteNote(int id)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Notes WHERE ID = @ID";
                command.Parameters.AddWithValue("@ID", id);
                
                return command.ExecuteNonQuery() > 0;
            }
        }

    public List<Note> SearchNotes(string keyword)
{
    var notes = new List<Note>();
    
    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Notes WHERE Title LIKE @Keyword OR Content LIKE @Keyword ORDER BY ModifiedDate DESC";
        command.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
        
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                notes.Add(new Note
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Title = reader["Title"]?.ToString() ?? "",
                    Content = reader["Content"]?.ToString() ?? "",
                    CreatedDate = DateTime.Parse(reader["CreatedDate"]?.ToString() ?? DateTime.Now.ToString()),
                    ModifiedDate = DateTime.Parse(reader["ModifiedDate"]?.ToString() ?? DateTime.Now.ToString()),
                    Color = reader["Color"]?.ToString() ?? "LightYellow",
                    PositionX = Convert.ToInt32(reader["PositionX"]),
                    PositionY = Convert.ToInt32(reader["PositionY"]),
                    Width = Convert.ToInt32(reader["Width"]),
                    Height = Convert.ToInt32(reader["Height"]),
                    IsPinned = Convert.ToInt32(reader["IsPinned"]) == 1,
                    Category = reader["Category"]?.ToString() ?? "General"
                });
            }
        }
    }
    return notes;
}
        private void AddNoteParameters(SqliteCommand command, Note note)
        {
            command.Parameters.AddWithValue("@Title", note.Title ?? "");
            command.Parameters.AddWithValue("@Content", note.Content ?? "");
            command.Parameters.AddWithValue("@CreatedDate", note.CreatedDate.ToString("O"));
            command.Parameters.AddWithValue("@ModifiedDate", DateTime.Now.ToString("O"));
            command.Parameters.AddWithValue("@Color", note.Color ?? "LightYellow");
            command.Parameters.AddWithValue("@PositionX", note.PositionX);
            command.Parameters.AddWithValue("@PositionY", note.PositionY);
            command.Parameters.AddWithValue("@Width", note.Width);
            command.Parameters.AddWithValue("@Height", note.Height);
            command.Parameters.AddWithValue("@IsPinned", note.IsPinned ? 1 : 0);
            command.Parameters.AddWithValue("@Category", note.Category ?? "General");
        }
    }
}