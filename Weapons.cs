using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RainbowSix
{
    public partial class Weapons : Form
    {
        private string Path = "Map";
        // provides a path
        public Weapons()
        {
            InitializeComponent();
        }

        private void Weapons_Load(object sender, EventArgs e)
        {
           // InitializeDatabase();
          // AddWeapons("R4C", 25);
         // AddWeapons("F2", 30);
          // AddWeapons("Smg12", 32);
            LoadWeapons();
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
                        CREATE TABLE WeaponTable(
                            Difficulty INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            Bullets INTEGER
                        );
                    ";
                    //these are the names for the colums

                    using (SQLiteCommand cmd = new SQLiteCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show(" 'WeaponTable' created!");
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

        private void AddWeapons(string name, int bullets)
        //new property to add the info
        {
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();
                string insert = @"
                        INSERT INTO WeaponTable
                           (Name,bullets)
                            Values(@name,@bullets);";
                // inserts the values
                using (SQLiteCommand cmd = new SQLiteCommand(insert, conn))
                {
                    {
                        // should be a paramarter for every value
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@bullets", bullets);

                        // execute query
                        cmd.ExecuteNonQuery();
                    }


                }





            }
        }
        private void LoadWeapons()
        //this loads the info
        {
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();
                string Querry = "SELECT * FROM WeaponTable";
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(Querry, conn))
                //this is the adapter
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);


                    dataGridViewWeapons.DataSource = dt;
                    //connects data grid
                }
            }
        }
    }
}
    


    

