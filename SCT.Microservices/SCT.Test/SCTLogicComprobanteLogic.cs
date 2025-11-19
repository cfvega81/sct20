using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SCT.Common.Contracts;
using SCT.Data;
using Xunit;

namespace SCT.Test
{
    [TestClass]
    public class SCTLogicComprobanteLogic
    {
        private readonly IComprobanteLogic comprobanteLogic;
        public SCTLogicComprobanteLogic(IComprobanteLogic comprobanteLogic)
        {
            this.comprobanteLogic = comprobanteLogic;
        }
        
        [TestMethod]
        public void GenerateCFDIPrintDocument()
        {
            
        }
    }
}
