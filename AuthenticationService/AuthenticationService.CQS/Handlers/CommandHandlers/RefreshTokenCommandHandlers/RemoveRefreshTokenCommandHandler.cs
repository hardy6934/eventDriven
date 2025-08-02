
using AuthenticationService.CQS.Commands.RefreshTokenCommands;
using AuthenticationService.DataBase;
using AuthenticationService.DataBase.Entities;
using AutoMapper;
using MediatR;

namespace AuthenticationService.CQS.Handlers.CommandHandlers.RefreshTokenCommandHandlers
{
    public class RemoveRefreshTokenCommandHandler : IRequestHandler<RemoveRefreshTokenCommand, int>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;
        public RemoveRefreshTokenCommandHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<int> Handle(RemoveRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            context.RefreshTokens.Remove(mapper.Map<RefreshToken>(request.refreshTokenDTO));
            return await context.SaveChangesAsync(cancellationToken);
        }
    }
}
