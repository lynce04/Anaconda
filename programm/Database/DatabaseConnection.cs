using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Database
{
    internal class DatabaseConnection
    {
        public SQLiteAsyncConnection database { get; private set; }

        public void Init()
        {
            if (database is not null)
                return;

            database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.DatabaseFlags);
        }
    }
}
