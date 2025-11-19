using SCT.Cancelacion.Contracts;

namespace SCT.Cancelacion.Commands
{
    internal class StartCommand : AsyncRelayCommand, IStartCommand
    {
        public StartCommand() :
            base(async () =>
            {


            }, (parameter) =>
            {
                return true;
            })
        { }
    }
}
