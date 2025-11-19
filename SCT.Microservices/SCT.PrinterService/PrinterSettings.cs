namespace SCT.PrinterService
{
    public class PrinterSettings
    {
        public PrinterSettings()
        {
            Origin = new string[] { };
            Url = String.Empty;
        }

        public string[] Origin { get; set; }
        public string Url { get; set; }
    }
}
