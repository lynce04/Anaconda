using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Conda_AI.Model
{
    [Table("ExternalAccount")]
    public class ExternalAccount: IIdentifiableModel
    {
        [PrimaryKey, AutoIncrement]
        public int ExternalAccount_Id { get; set; }
        [NotNull]
        public string Provider { get; set; }
        [NotNull]
        public string Token { get; set; }

        public int GetIdentifier() => ExternalAccount_Id;
    }
}
