using SCT.Common.Models;
using System.ComponentModel.Design.Serialization;
using System.Security.Cryptography;

namespace SCT.Common;

public static class Constants
{
    public static class Settings
    {
        public const int PdfImageDpi = 96;
        public const string GENERALES = "generales";
        public const string CONTABLE = "contable";
        public const string KEY_PASS_FE = "key-pass-fe";
        public const string EMAIL = "email_config";
    }

    public static class TipoDeComprobante
    {
        public const string Ingreso = "I";
        public const string Egreso = "E";
        public const string Pago = "P";
        public const string Traslado = "T";
    }

    public static class MimeTypes
    {
        public const string DOCX = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        public const string ZIP = "application/zip";
        public const string XML = "text/xml";
        public const string PDF = "application/pdf";
        public const string JSON = "text/json";
    }

    public static int CANTIDAD { get; set; } = 6;
    public static int IMPORTE { get; set; } = 6;
    public static int IMPORTEMXN { get; set; } = 2;
    public static int PESO { get; set; } = 3;

    public static class CFDI
    {
        public const string RFC_GENERICO = "XEXX010101000";
        public static class Formato
        {
            public const string Fecha = "yyyy-MM-ddTHH:mm:ss";
            public const string FechaNomina = "yyyy-MM-dd";
            public static string Cantidad => $"F{CANTIDAD}";
            public static string Importe => $"F{IMPORTE}";
            public static string ImporteMXN => $"F{IMPORTEMXN}";
            public static string Peso => $"F{PESO}";
        }
        public static class VER_3_3
        {
            public const string VER = "3.3";
            public static class MDP
            {
                public const string PUE = "PUE";
                public const string PPD = "PPD";
            }
            public class TDC
            {
                public const string INGRESO = "I";
                public const string PAGO = "P";
                public const string EGRESO = "E";
                public const string PAGO_MONEDA = "XXX";
                public const string PAGO_USO_CFDI = "P01";
                public const string PAGO_CVE_PROD_SERV = "84111506";
                public const string PAGO_CVE_UNIDAD = "ACT";
                public const string PAGO_DESCRIPCION = "Pago";
            }
        }
        public static class VER_4_0
        {
            public const string VER = "4.0";
            public const string EXPORTACION_NO_APLICA = "01";
            public const string OBJETO_IMP_NO = "01";
            public const string OBJETO_IMP_SI = "02";
            public const string PAIS = "MEX";
            public static class MDP
            {
                public const string PUE = "PUE";
                public const string PPD = "PPD";
            }
            public class TDC
            {
                public const string INGRESO = "I";
                public const string PAGO = "P";
                public const string NOMINA = "N";
                public const string EGRESO = "E";
                public const string PAGO_MONEDA = "XXX";
                public const string PAGO_USO_CFDI = "CP01";
                public const string PAGO_CVE_PROD_SERV = "84111506";
                public const string PAGO_CVE_UNIDAD = "ACT";
                public const string PAGO_DESCRIPCION = "Pago";
            }
        }
        public static string FDP_Efectivo(string cfdi_ver) => cfdi_ver switch
        {
            VER_3_3.VER => "01",
            VER_4_0.VER => "01",
            _ => "01"
        };

        public static string FDP_Transferencia(string cfdi_ver) => cfdi_ver switch
        {
            VER_3_3.VER => "03",
            VER_4_0.VER => "03",
            _ => "03"
        };

        public static string MDP_PagoUnaExhibicion(string cfdi_ver) => cfdi_ver switch
        {
            VER_3_3.VER => VER_3_3.MDP.PUE,
            VER_4_0.VER => VER_4_0.MDP.PUE,
            _ => string.Empty
        };
    }

    public static class CARTA_PORTE
    {
        public const string KG = "KGM";
        public const string SI = "Sí";
        public const string NO = "No";
        public const string ORIGEN = "Origen";
        public const string DESTINO = "Destino";

    }

    public static class CUOTA
    {
        public const string ORDINARIA_FOLIO_DESCRIPCION = "Folio para las cuotas ordinarias";
        public const string EXTRAORDINARIA_FOLIO_DESCRIPCION = "Folio para las cuotas extraordinarias";
        public const string CASTIGO_FOLIO_DESCRIPCION = "Folio para las cuotas de castigo";
        public const string MANEJO_CUENTA_FOLIO_DESCRIPCION = "Folio para las cuotas de manejo de cuenta";
        public const string NUEVO_INGRESO_FOLIO_DESCRIPCION = "Folio para las cuotas de nuevo ingreso";
        public const string PAGO_FOLIO_DESCRIPCION = "Folio para las cuotas pagadas";
        public const string PAGO_SERIE = "CP";
        public const string MANEJO_CUENTA_DESCRIPCION = "Cuota por Manejo de Cuenta";
        public const string ADMINISTRATIVA_DESCRIPCION = "Cuota Administrativa";

    }

    public static class TipoImpuesto
    {
        public const string RETENCION = "R";
        public const string TRASLADO = "T";
    }

    public static class SETTING
    {
        public const string CUO_3_3 = "cuota_3_3";
        public const string VIA_3_3 = "viaje_3_3";
        public const string CUO_4_0 = "cuota_4_0";
        public const string VIA_4_0 = "viaje_4_0";
    }

    public static class Folios
    {
        public const string EnProceso = "En proceso";
        public const string Generado = "Generado";
        public const string Cancelado = "Cancelado";
        public static string ObtenerDescripcion(FolioEstatus estatus) => estatus switch
        {
            FolioEstatus.EnProceso => EnProceso,
            FolioEstatus.Generado => Generado,
            FolioEstatus.Cancelado => Cancelado,
            _ => "No definido"
        };
    }

    public static class Headers
    {
        public const string Version = "SCT-Version";
        public const string Authorization = "Authorization";
    }

    public static class App_Settings
    {
        public const string SCT_AlianzaServices = "AppSettings:SCT.Alianza.Services";
    }

    public static string ZERO_MXN => 0M.ToImporteMXN();
    public const string ZERO = "0";
    public const string ONE = "1";
    public const string MONEDA_NACIONAL = "MXN";
    public const string EMAIL_SERVICES = "services@sct20.net";
    public const string EMAIL_MIGRATIONS = "migrations@sct20.net";
    public const string ROOT = "~";
    public const string POLICY = "CorsPolicy";
    public const string DOWNLOADPOLICY = "DownloadCorsPolicy";
    public const string REGEX_PHONE = "^\\d{10}$";
    public const string REGEX_PASSW = "^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$ %^&*-]).{8,}$";

    public const long UPLOAD_MAX_SIZE = 999999999L;
    public const string OK = "ok";

    public const string FOLIO_CONTRARECIBO_VIAJE = "CV";
    public const string FOLIO_ORDENTRABAJO = "OT";
    public const string FOLIO_LIQUIDACIONES = "LQ";
    public const string FOLIO_CUOTA_ADMINISTRATIVA = "MA";
    public const string FOLIO_MANEJO_CUENTA = "MC";
    public const string FOLIO_NOTA_CREDITO = "NC";
    public const string FOLIO_CHEQUES = "CH";
    public const string FOLIO_TRANSFERENCIA = "TR";

    public const string ENVIRONMENT_VERSION_NAME = "SCT_VERSION";
    public const string FP = "FINGERPRINT";
    public const string FINGER_MATCH = "d2luZG93LnZhbGlkYXRlRmluZ2VyUHJpbnQgPSBmdW5jdGlvbigpIHsgbGV0IGEwID0gMDsgbGV0IGExID0gMDsgbGV0IGEyID0gMDsgbGV0IGFhID0gMDsgbGV0IGEzID0gMDsgbGV0IGE0ID0gMDsgIGV2YWwoYXRvYihmaW5nZXJwcmludCkpOyBldmFsKGF0b2IocmN2KCdmaW5nZXJ2YWxpZGF0b3InKSkpOyB9";
    public const string FINGER_FAIL = "ZG9jdW1lbnQucXVlcnlTZWxlY3RvcignYm9keScpLnJlbW92ZUF0dHJpYnV0ZSgnYXVyZWxpYS1hcHAnKTtkb2N1bWVudC5xdWVyeVNlbGVjdG9yKCdib2R5JykuaW5uZXJUZXh0ID0gIkZpbmdlcnByaW50IGNhbm5vdCBiZSB2YWxpZGF0ZWQiOw==";
    public const string RC = "d2luZG93LnJjdiA9IGZ1bmN0aW9uIChjKSB7IGxldCBzID0gMCwgZSA9IDAsIGggPSBkb2N1bWVudC5jb29raWUsIHUgPSB1bmVzY2FwZTsgaWYgKGgubGVuZ3RoID4gMCkgeyBzID0gaC5pbmRleE9mKGMgKyAnPScpOyBpZiAocyAhPSAtMSkgeyBzID0gcyArIGMubGVuZ3RoICsgMTsgZSA9IGguaW5kZXhPZignOycsIHMpOyBpZiAoZSA9PSAtMSkgeyBlID0gaC5sZW5ndGg7IH0gcmV0dXJuIHUoaC5zdWJzdHJpbmcocywgZSkpOyB9IH0gcmV0dXJuICcnOyB9";
    public const string FIN = "ZGVsZXRlIHdpbmRvdy5yY3Y7IGRlbGV0ZSB3aW5kb3cudmFsaWRhdGVGaW5nZXJQcmludDsgZmluZ2VycHJpbnQgPSB1bmRlZmluZWQ7";
    public const string INI = "Y29uc3QgbXR5ID0gYXRvYjsgY29uc3Qgc3BuID0gZXZhbDsgKGZ1bmN0aW9uIChlKSB7IGNvbnN0IHsgbXR5OiB4eHgsIHNwbjogeXl5IH0gPSBlOyB5eXkoeHh4KHJjdignZmluZ2VybWF0Y2gnKSkpOyBpZiAodHlwZW9mICh2YWxpZGF0ZUZpbmdlclByaW50KSA9PSAndW5kZWZpbmVkJykgeyB5eXkoeHh4KHJjdignZmluZ2VyZmFpbCcpKSk7IH0gZWxzZSB7IHZhbGlkYXRlRmluZ2VyUHJpbnQoKTsgfSB9KSh7IG10eSwgc3BuIH0pOw==";
    public const string TMP = "dmFyIGJiID0gbmV3IERhdGUoezB9KTsgdmFyIGNjID0gbmV3IERhdGUoYTAsIGExLCBhMik7aWYgKGJiID4gY2MpIHt7IHZhciBiMCA9IGRvY3VtZW50LnF1ZXJ5U2VsZWN0b3IoYWEpOyBiMC5yZW1vdmVBdHRyaWJ1dGUoYTMpOyBiMC5pbm5lclRleHQgPSBhNCB9fTs=";
}
