using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models.Operations;

namespace SCT.Common.Operaciones;

//[Obsolete]
//public class VerificarBoletaDisponibleOperation : IOperation<VerificarBoletaDisponibleModel>
//{
//    private readonly ISCTData data;
//    private readonly VerificarBoletaDisponibleModel model;

//	public VerificarBoletaDisponibleOperation(VerificarBoletaDisponibleModel model, ISCTData data)
//	{
//		this.data = data;
//		this.model = model;
//	}

//	public async Task<VerificarBoletaDisponibleModel> Execute()
//	{
//        //VerificarBoletaDisponibleModel verificarBoletaDisponibleModel = model;
//        //verificarBoletaDisponibleModel.EstaDisponible = !(await (from e in data.Query<ContrareciboViajeDetalle>()
//        //	where e.Boleta == model.Boleta
//        //	select e).AnyAsync());
//        //return model;
//        return null;
//	}

//    public async Task<VerificarBoletaDisponibleModel> ExecuteAsync(VerificarBoletaDisponibleModel value)
//    {
//        //VerificarBoletaDisponibleModel verificarBoletaDisponibleModel = value;
//        //verificarBoletaDisponibleModel.EstaDisponible = !(await (from e in data.Query<ContrareciboViajeDetalle>()
//        //                                                         where e.Boleta == value.Boleta
//        //                                                         select e).AnyAsync());
//        //return value;
//        return null;
//    }
//}
