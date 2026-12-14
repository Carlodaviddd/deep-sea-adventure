using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Deep_Sea_Adventure
{
	internal class SavedScores
	{
		private static List<UserScore> _scores = new List<UserScore>();
		public static List<UserScore> Scores { get { return _scores; } }

		private static readonly SqliteConnection connection;

		static SavedScores()
		{
			AppDomain.CurrentDomain.ProcessExit += dtor;

			connection = new SqliteConnection("Data Source=scores.db");
			connection.Open();
			using var cmdCreate = connection.CreateCommand();
			cmdCreate.CommandText = """
				CREATE TABLE IF NOT EXISTS GameHistory (
					Id INTEGER PRIMARY KEY AUTOINCREMENT,
					Name TEXT NOT NULL,
					Score INTEGER NOT NULL,
					Played TEXT NOT NULL
				);
				""";
			cmdCreate.ExecuteNonQuery();
			connection.Close();

			UpdateScores();
		}

		private static void dtor(object? obj, EventArgs evt)
		{
			connection.Dispose();
		}

		public static void WriteScore(UserScore score)
		{
			connection.Open();
			using var cmdWrite = connection.CreateCommand();
			cmdWrite.CommandText = """
				INSERT INTO GameHistory (Name, Score, Played)
				VALUES ($name, $score, $played);
				""";
			cmdWrite.Parameters.AddWithValue("name", score.Name);
			cmdWrite.Parameters.AddWithValue("score", score.Score);
			cmdWrite.Parameters.AddWithValue("played", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
			cmdWrite.ExecuteNonQuery();
			connection.Close();

			UpdateScores();
		}

		private static void UpdateScores()
		{
			connection.Open();
			using var cmdInitScores = connection.CreateCommand();
			cmdInitScores.CommandText = """
				SELECT Name, Score, Played FROM GameHistory
				ORDER BY Id;
				""";
			var reader = cmdInitScores.ExecuteReader();
			_scores = new List<UserScore>();
			while (reader.Read())
			{
				_scores.Add(new UserScore() { Name = reader.GetString(0), Score = reader.GetInt32(1), Played = reader.GetString(2) });
			}
			reader.Close();
			connection.Close();
		}

		public class UserScore
		{
			public required string Name { get; set; }
			public required int Score { get; set; }
			// When the game was saved; filled in when the score is read back
			public string Played { get; set; } = "";
		}
	}
}
