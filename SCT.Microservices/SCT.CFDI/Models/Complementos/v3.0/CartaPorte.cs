using SCT.Common.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v3_0
{
    public class CartaPorte : CartaPorteAbstract
    {
        [XmlAttribute] public string Version { get { return "3.0"; } set { } }
        [XmlAttribute] public string IdCCP { get; set; }
        [XmlAttribute] public string TranspInternac { get; set; }
        [XmlAttribute] public string RegimenAduanero { get; set; }
        [XmlAttribute] public string EntradaSalidaMerc { get; set; }
        [XmlAttribute] public string PaisOrigenDestino { get; set; }
        [XmlAttribute] public string ViaEntradaSalida { get; set; }
        [XmlAttribute] public string TotalDistRec { get; set; }
        [XmlAttribute] public string RegistroISTMO { get; set; }
        [XmlAttribute] public string UbicacionPoloOrigen { get; set; }
        [XmlAttribute] public string UbicacionPoloDestino { get; set; }
        [XmlElement] public CartaPorte_Ubicaciones Ubicaciones { get; set; }
        [XmlElement] public CartaPorte_Mercancias Mercancias { get; set; }
        [XmlElement] public CartaPorte_FiguraTransporte FiguraTransporte { get; set; }

    }

    public class CartaPorte_Ubicaciones
    {
        [XmlElement] public CartaPorte_Ubicaciones_Ubicacion[] Ubicacion { get; set; }
    }

    public class CartaPorte_Ubicaciones_Ubicacion
    {
        [XmlAttribute] public string TipoUbicacion { get; set; }
        [XmlAttribute] public string IDUbicacion { get; set; }
        [XmlAttribute] public string RFCRemitenteDestinatario { get; set; }
        [XmlAttribute] public string NombreRemitenteDestinatario { get; set; }
        [XmlAttribute] public string NumRegIdTrib { get; set; }
        [XmlAttribute] public string ResidenciaFiscal { get; set; }
        [XmlAttribute] public string NumEstacion { get; set; }
        [XmlAttribute] public string NombreEstacion { get; set; }
        [XmlAttribute] public string NavegacionTrafico { get; set; }
        [XmlAttribute] public string FechaHoraSalidaLlegada { get; set; }
        [XmlAttribute] public string TipoEstacion { get; set; }
        [XmlAttribute] public string DistanciaRecorrida { get; set; }
        [XmlElement] public CartaPorte_Ubicaciones_Ubicacion_Domicilio Domicilio { get; set; }

    }

    public class CartaPorte_Ubicaciones_Ubicacion_Domicilio
    {
        [XmlAttribute] public string Calle { get; set; }
        [XmlAttribute] public string NumeroExterior { get; set; }
        [XmlAttribute] public string NumeroInterior { get; set; }
        [XmlAttribute] public string Colonia { get; set; }
        [XmlAttribute] public string Localidad { get; set; }
        [XmlAttribute] public string Referencia { get; set; }
        [XmlAttribute] public string Municipio { get; set; }
        [XmlAttribute] public string Estado { get; set; }
        [XmlAttribute] public string Pais { get; set; }
        [XmlAttribute] public string CodigoPostal { get; set; }

    }

    public class CartaPorte_Mercancias
    {
        [XmlAttribute] public string PesoBrutoTotal { get; set; }
        [XmlAttribute] public string UnidadPeso { get; set; }
        [XmlAttribute] public string PesoNetoTotal { get; set; }
        [XmlAttribute] public string NumTotalMercancias { get; set; }
        [XmlAttribute] public string CargoPorTasacion { get; set; }
        [XmlAttribute] public string LogisticaInversaRecoleccionDevolucion { get; set; }
        [XmlElement] public CartaPorte_Mercancias_Mercancia[] Mercancia { get; set; }
        [XmlElement] public CartaPorte_Mercancias_Autotransporte Autotransporte { get; set; }

    }

    public class CartaPorte_Mercancias_Mercancia
    {
        [XmlAttribute] public string BienesTransp { get; set; }
        [XmlAttribute] public string ClaveSTCC { get; set; }
        [XmlAttribute] public string Descripcion { get; set; }
        [XmlAttribute] public string Cantidad { get; set; }
        [XmlAttribute] public string ClaveUnidad { get; set; }
        [XmlAttribute] public string Unidad { get; set; }
        [XmlAttribute] public string Dimensiones { get; set; }
        [XmlAttribute] public string MaterialPeligroso { get; set; }
        [XmlAttribute] public string CveMaterialPeligroso { get; set; }
        [XmlAttribute] public string Embalaje { get; set; }
        [XmlAttribute] public string DescripEmbalaje { get; set; }
        [XmlAttribute] public string SectorCOFEPRIS { get; set; }
        [XmlAttribute] public string NombreIngredienteActivo { get; set; }
        [XmlAttribute] public string NomQuimico { get; set; }
        [XmlAttribute] public string DenominacionGenericaProd { get; set; }
        [XmlAttribute] public string DenominacionDistintivaProd { get; set; }
        [XmlAttribute] public string Fabricante { get; set; }
        [XmlAttribute] public string FechaCaducidad { get; set; }
        [XmlAttribute] public string LoteMedicamento { get; set; }
        [XmlAttribute] public string FormaFarmaceutica { get; set; }
        [XmlAttribute] public string CondicionesEspTransp { get; set; }
        [XmlAttribute] public string RegistroSanitarioFolioAutorizacion { get; set; }
        [XmlAttribute] public string PermisoImportacion { get; set; }
        [XmlAttribute] public string FolioImpoVUCEM { get; set; }
        [XmlAttribute] public string NumCAS { get; set; }
        [XmlAttribute] public string RazonSocialEmpImp { get; set; }
        [XmlAttribute] public string NumRegSanPlagCOFEPRIS { get; set; }
        [XmlAttribute] public string DatosFabricante { get; set; }
        [XmlAttribute] public string DatosFormulador { get; set; }
        [XmlAttribute] public string DatosMaquilador { get; set; }
        [XmlAttribute] public string UsoAutorizado { get; set; }
        [XmlAttribute] public string PesoEnKg { get; set; }
        [XmlAttribute] public string ValorMercancia { get; set; }
        [XmlAttribute] public string Moneda { get; set; }
        [XmlAttribute] public string FraccionArancelaria { get; set; }
        [XmlAttribute] public string UUIDComercioExt { get; set; }
        [XmlAttribute] public string TipoMateria { get; set; }
        [XmlAttribute] public string DescripcionMateria { get; set; }

        [XmlElement] public CartaPorte_Mercancias_Mercancia_CantidadTransporta[] CantidadTransporta { get; set; }
        [XmlElement] public CartaPorte_Mercancias_Mercancia_DetalleMercancia DetalleMercancia { get; set; }

    }

    public class CartaPorte_Mercancias_Mercancia_CantidadTransporta
    {
        [XmlAttribute] public string Cantidad { get; set; }
        [XmlAttribute] public string IDOrigen { get; set; }
        [XmlAttribute] public string IDDestino { get; set; }
        [XmlAttribute] public string CvesTransporte { get; set; }

    }

    public class CartaPorte_Mercancias_Mercancia_DetalleMercancia
    {
        [XmlAttribute] public string UnidadPesoMerc { get; set; }
        [XmlAttribute] public string PesoBruto { get; set; }
        [XmlAttribute] public string PesoNeto { get; set; }
        [XmlAttribute] public string PesoTara { get; set; }
        [XmlAttribute] public string NumPiezas { get; set; }

    }

    public class CartaPorte_Mercancias_Autotransporte
    {
        [XmlAttribute] public string PermSCT { get; set; }
        [XmlAttribute] public string NumPermisoSCT { get; set; }
        [XmlElement] public CartaPorte_Mercancias_Autotransporte_IdentificacionVehicular IdentificacionVehicular { get; set; }
        [XmlElement] public CartaPorte_Mercancias_Autotransporte_Seguros Seguros { get; set; }
        [XmlElement] public CartaPorte_Mercancias_Autotransporte_Remolques Remolques { get; set; }

    }

    public class CartaPorte_Mercancias_Autotransporte_IdentificacionVehicular
    {
        [XmlAttribute] public string ConfigVehicular { get; set; }
        [XmlAttribute] public string PesoBrutoVehicular { get; set; }
        [XmlAttribute] public string PlacaVM { get; set; }
        [XmlAttribute] public string AnioModeloVM { get; set; }
    }

    public class CartaPorte_Mercancias_Autotransporte_Seguros
    {
        [XmlAttribute] public string AseguraRespCivil { get; set; }
        [XmlAttribute] public string PolizaRespCivil { get; set; }
        [XmlAttribute] public string AseguraMedAmbiente { get; set; }
        [XmlAttribute] public string PolizaMedAmbiente { get; set; }
        [XmlAttribute] public string AseguraCarga { get; set; }
        [XmlAttribute] public string PolizaCarga { get; set; }
        [XmlAttribute] public string PrimaSeguro { get; set; }
    }

    public class CartaPorte_Mercancias_Autotransporte_Remolques
    {  
        [XmlElement] public CartaPorte_Mercancias_Autotransporte_Remolques_Remolque[] Remolque { get; set; }
    }

    public class CartaPorte_Mercancias_Autotransporte_Remolques_Remolque
    {
        [XmlAttribute] public string SubTipoRem { get; set; }
        [XmlAttribute] public string Placa { get; set; }
    }

    public class CartaPorte_FiguraTransporte
    {
        [XmlElement] public CartaPorte_FiguraTransporte_TiposFigura[] TiposFigura { get; set; }
    }

    public class CartaPorte_FiguraTransporte_TiposFigura
    {
        [XmlAttribute] public string TipoFigura { get; set; }
        [XmlAttribute] public string RFCFigura { get; set; }
        [XmlAttribute] public string NumLicencia { get; set; }
        [XmlAttribute] public string NombreFigura { get; set; }
        [XmlAttribute] public string NumRegIdTribFigura { get; set; }
        [XmlAttribute] public string ResidenciaFiscalFigura { get; set; }
        [XmlElement] public CartaPorte_FiguraTransporte_TiposFigura_PartesTransporte[] PartesTransporte { get; set; }
        [XmlElement] public CartaPorte_FiguraTransporte_TiposFigura_Domicilio Domicilio { get; set; }

    }

    public class CartaPorte_FiguraTransporte_TiposFigura_PartesTransporte
    { 
        [XmlAttribute] public string ParteTransporte { get; set; }
    }

    public class CartaPorte_FiguraTransporte_TiposFigura_Domicilio
    { 
        [XmlAttribute] public string Calle { get; set; }
        [XmlAttribute] public string NumeroExterior { get; set; }
        [XmlAttribute] public string NumeroInterior { get; set; }
        [XmlAttribute] public string Colonia { get; set; }
        [XmlAttribute] public string Localidad { get; set; }
        [XmlAttribute] public string Referencia { get; set; }
        [XmlAttribute] public string Municipio { get; set; }
        [XmlAttribute] public string Estado { get; set; }
        [XmlAttribute] public string Pais { get; set; }
        [XmlAttribute] public string CodigoPostal { get; set; }
    }
}
