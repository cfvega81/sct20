using SCT.Cancelacion.Contracts;

namespace SCT.Cancelacion.Commands
{
    internal class StopCommand : AsyncRelayCommand, IStopCommand
    {
        public StopCommand() :
            base(async () =>
            {

            }, (parameter) =>
            {
                return true;
            })
        { }
    }
}
