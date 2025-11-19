using System;

namespace SCT.Cfdi.Cancelations.Models
{
    public class FileModel
    {
        public string FileName { get; set; }
        public Estatus Estatus { get; set; }
        public string Comments { get; set; }
        public Guid UUID { get; set; }
    }
}
