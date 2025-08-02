using AuthenticationService.CQS.Commands.RefreshTokenCommands;
using AuthenticationService.DataBase;
using AuthenticationService.DataBase.Entities;
using AutoMapper;
using MediatR;

namespace AuthenticationService.CQS.Handlers.CommandHandlers.RefreshTokenCommandHandlers
{
    class AddRefreshTokenCommandHandler : IRequestHandler<AddRefreshTokenCommand, int>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;
        public AddRefreshTokenCommandHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<int> Handle(AddRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var entEntry = await context.RefreshTokens.AddAsync(mapper.Map<RefreshToken>(request.refreshTokenDTO), cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return entEntry.Entity.Id;
        }
    }
}
