using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace RainbowSix
{
    public partial class Form1 : Form
    {
        private string Path = "Rainbow";
        // provides a path
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // InitializeDatabase();
            //AddRainbow("Sledge", 35);
           // AddRainbow("Zero", 30);
           // AddRainbow("Kali", 25);
           LoadRainbow();
            // i create the table then add the info on their and then load up the table.



        }

        private string dbPath = "MyDatabase.db"; // Relative path 

        private void InitializeDatabase()
        {
            // Check if database file already exists
            //if (!File.Exists(dbPath))
            {
                // If it doesn't exist, it will create it
                SQLiteConnection.CreateFile(dbPath);
                MessageBox.Show("Database created!");

                // creates the table
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    conn.Open();

                    string createTableQuery = @"
                        CREATE TABLE RainbowTable(
                            Attacker INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            Age INTEGER
                        );
                    ";
                    //these are the names for the colums

                    using (SQLiteCommand cmd = new SQLiteCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Table 'Rainbow' created!");
                    }
                    //message box saying i created the table
                }
            }
            //  else
            {
                MessageBox.Show("Database already exists.");
            }
            //message box saying database already excisted
        }

        private void AddRainbow(string name, int age)
        //new property to add the info
        {
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();
                string insert = @"
                        INSERT INTO RAINBOWTABLE
                           (Name,Age)
                            Values(@name,@age);";
                // inserts the values
                using (SQLiteCommand cmd = new SQLiteCommand(insert, conn))
                {
                    {
                        // should be a paramarter for every value
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@age", age);

                        // execute query
                        cmd.ExecuteNonQuery();
                    }


                }





            }
        }
        private void LoadRainbow()
        //this loads the info
        {
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();
                string Querry = "SELECT * FROM RAINBOWTABLE";
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(Querry, conn))
                //this is the adapter
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);


                    dataGridViewRainbow.DataSource = dt;
                    //connects data grid
                }
            }
        }

        private void buttonForm_Click(object sender, EventArgs e)
        {

        }
    }
}
    




