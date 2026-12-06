using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows;

public static class DatabaseHelper
{
    private static readonly string _mainConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LabOOP1"].ConnectionString;

    public static string ConnectionString => _mainConnectionString;

    public static bool DatabaseExists()
    {
        try
        {
            using var connection = new SqlConnection(_mainConnectionString);
            connection.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static void RunCreateScripts()
    {
        string createDbScriptPath = @"C:\Users\Антон Шевчик\Documents\2 курс\4 семестр\ООП\Lab4-lab12\WPF\WPF\db\ADO.NET\CreateDatabase.sql";
        string createTablesScriptPath = @"C:\Users\Антон Шевчик\Documents\2 курс\4 семестр\ООП\Lab4-lab12\WPF\WPF\db\ADO.NET\CreateTables.sql";

        if (!File.Exists(createDbScriptPath) || !File.Exists(createTablesScriptPath))
        {
            MessageBox.Show($"Один из файлов скрипта не найден:\n{createDbScriptPath}\n{createTablesScriptPath}");
            return;
        }

    
            string createDbScript = File.ReadAllText(createDbScriptPath);
            string createTablesScript = File.ReadAllText(createTablesScriptPath);

            var createDbCommands = createDbScript.Split(new[] { "\r\nGO\r\n", "\nGO\n", "\rGO\r" }, StringSplitOptions.RemoveEmptyEntries);
            var createTablesCommands = createTablesScript.Split(new[] { "\r\nGO\r\n", "\nGO\n", "\rGO\r" }, StringSplitOptions.RemoveEmptyEntries);

            using var masterConnection = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;");
            masterConnection.Open();

            foreach (var cmd in createDbCommands)
            {
                var trimmedCmd = cmd.Trim();
                if (!string.IsNullOrEmpty(trimmedCmd))
                {
                    using var command = new SqlCommand(trimmedCmd, masterConnection);
                    command.ExecuteNonQuery();
                }
            }

            masterConnection.Close();

            using var dbConnection = new SqlConnection(_mainConnectionString);
            dbConnection.Open();

            foreach (var cmd in createTablesCommands)
            {
                var trimmedCmd = cmd.Trim();
                if (!string.IsNullOrEmpty(trimmedCmd))
                {
                    using var command = new SqlCommand(trimmedCmd, dbConnection);
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("База данных и объекты успешно созданы.");

    }
}
