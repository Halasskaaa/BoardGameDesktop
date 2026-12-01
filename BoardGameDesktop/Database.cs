using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGameDesktop
{
    internal class Database
    {
        private const string ConnectionString = "Server=localhost; Database=boardgamesdb;Uid=root;Pwd=";

        public static List<BoardGame> GetBoardGames()
        {
            var boardgames = new List<BoardGame>();

            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();

                string query = "SELECT * FROM boardgames";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32("id");
                        string name = reader.GetString("name");
                        string category = reader.GetString("category");
                        int players = reader.GetInt32("players");


                        boardgames.Add(new BoardGame(id, name, category, players));
                    }
                }
            }
            return boardgames;
        }
    }
}
