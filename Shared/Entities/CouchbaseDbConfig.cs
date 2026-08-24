using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Entities
{
    public class CouchbaseDbConfig
    {
        public string ConnectionString { get; set; } = default!;

        public string UserName { get; set; } = default!;

        public string Password { get; set; } = default!;
    }
}
