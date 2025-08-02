using AuthenticationService.CQS.Commands.AccountCommands;
using AuthenticationService.DataBase;
using AuthenticationService.DataBase.Entities;
using AutoMapper;
using MediatR;

namespace AuthenticationService.CQS.Handlers.CommandHandlers.AccountCommandHandlers
{
    public class AddAccountCommandHandler: IRequestHandler<AddAccountCommand, int>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;
        public AddAccountCommandHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }


        public async Task<int> Handle(AddAccountCommand request, CancellationToken cancellationToken)
        {
            var entEntry = await context.Accounts.AddAsync(mapper.Map<Account>(request.accountDTO), cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return entEntry.Entity.Id; 
        }
    }
}
