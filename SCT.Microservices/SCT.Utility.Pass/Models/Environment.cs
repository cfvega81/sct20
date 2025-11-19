using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCT.Utility.Pass.Models
{
    internal class Environment
    {
        public string UrlTemplate { get; set; }
        public EnvironmentApis Apis { get; set; }
    }

    public class EnvironmentApis
    {
        public EnvironmentApisAuth Auth { get; set; }
    }

    public class EnvironmentApisAuth
    {
        public string Base { get; set; }
        public int Port { get; set; }
        public string Login { get; set; }
    }
}
