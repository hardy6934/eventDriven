using AuthenticationService.CQS.Commands.AccountCommands;
using AuthenticationService.DataBase;
using AuthenticationService.DataBase.Entities;
using AutoMapper;
using MediatR;

namespace AuthenticationService.CQS.Handlers.CommandHandlers.AccountCommandHandlers
{
    public class DeleteAccountCommandHandler : IRequestHandler<DeleteAccountCommand, int>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;
        public DeleteAccountCommandHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }


        public async Task<int> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
        {
            context.Accounts.Remove(mapper.Map<Account>(request.accountDTO));
            var res = await context.SaveChangesAsync(cancellationToken);

            return res;
        }
    }
}
