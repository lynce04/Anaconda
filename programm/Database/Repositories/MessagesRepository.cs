using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Database.Repositories
{
    public class MessagesRepository(DatabaseConnection databaseConnection) : AbstractRepository<Model.Message>(databaseConnection)
    {}
}
