using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Database
{

    /// <summary>
    /// Represents a connection to a SQLite database, providing asynchronous access to database operations.
    /// </summary>
    /// <remarks>This class initializes and manages a single instance of an asynchronous SQLite database
    /// connection. The connection is created lazily when the <see cref="Init"/> method is called.</remarks>
    public class DatabaseConnection
    {
        public SQLiteAsyncConnection Database { get; private set; }

        public DatabaseConnection()
        {
            if (Database is not null)
                return;

            Database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.DatabaseFlags);
        }
    }
}
