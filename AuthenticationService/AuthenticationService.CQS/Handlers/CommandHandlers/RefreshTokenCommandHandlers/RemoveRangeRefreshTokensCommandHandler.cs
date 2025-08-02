
using AuthenticationService.CQS.Commands.RefreshTokenCommands;
using AuthenticationService.DataBase;
using AuthenticationService.DataBase.Entities;
using AutoMapper;
using MediatR;

namespace AuthenticationService.CQS.Handlers.CommandHandlers.RefreshTokenCommandHandlers
{
    public class RemoveRangeRefreshTokensCommandHandler : IRequestHandler<RemoveRangeRefreshTokensCommand, int>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;
        public RemoveRangeRefreshTokensCommandHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<int> Handle(RemoveRangeRefreshTokensCommand request, CancellationToken cancellationToken)
        {
            context.RefreshTokens.RemoveRange(request.refreshTokenDTOs.Select(mapper.Map<RefreshToken>));

            return await context.SaveChangesAsync(cancellationToken);
        }
    }
}
